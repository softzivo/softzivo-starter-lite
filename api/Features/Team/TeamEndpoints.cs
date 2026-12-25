using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Starter.Api.Data;
using Starter.Api.Email;
using Starter.Api.Features.Auth;

namespace Starter.Api.Features.Team;

public record TeamResponse(string Name, IReadOnlyList<MemberResponse> Members, IReadOnlyList<PendingInvite> Invites);

public record MemberResponse(Guid Id, string Name, string Email, Role Role, DateTime CreatedAt, int Projects);

public record PendingInvite(Guid Id, string Email, Role Role, DateTime ExpiresAt);

public record SaveTeamRequest([Required, StringLength(100)] string Name);

public record InviteRequest([Required, EmailAddress, StringLength(254)] string Email, Role Role);

/// <summary>The link is shown once, so an owner can send it by hand when there is no mail server.</summary>
public record InviteCreated(string Link);

public record ChangeRoleRequest(Role Role);

/// <summary>Everyone in the team can read. Only owners can change anything.</summary>
public static class TeamEndpoints
{
    private static readonly TimeSpan InviteTime = TimeSpan.FromDays(7);

    public static void MapTeam(this IEndpointRouteBuilder api)
    {
        var team = api.MapGroup("/team").WithTags("Team").RequireAuthorization();
        team.MapGet("/", Read);
        team.MapPut("/", Save).OwnersOnly();
        team.MapPost("/invites", Invite).OwnersOnly();
        team.MapDelete("/invites/{id:guid}", CancelInvite).OwnersOnly();
        team.MapPut("/members/{id:guid}", ChangeRole).OwnersOnly();
        team.MapDelete("/members/{id:guid}", Remove).OwnersOnly();
    }

    private static async Task<Ok<TeamResponse>> Read(CurrentUser me, AppDbContext db, TimeProvider clock, CancellationToken ct)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var name = await db.Teams.Where(t => t.Id == me.TeamId).Select(t => t.Name).SingleAsync(ct);
        var members = await db.Users
            .Where(u => u.TeamId == me.TeamId)
            .OrderByDescending(u => u.Role).ThenBy(u => u.CreatedAt)
            .Select(u => new MemberResponse(
                u.Id, u.Name, u.Email, u.Role, u.CreatedAt,
                db.Projects.Count(p => p.LeadId == u.Id && p.Status != ProjectStatus.Done)))
            .ToListAsync(ct);
        var invites = me.IsOwner
            ? await db.Invites
                .Where(i => i.TeamId == me.TeamId && i.ExpiresAt > now)
                .OrderBy(i => i.ExpiresAt)
                .Select(i => new PendingInvite(i.Id, i.Email, i.Role, i.ExpiresAt))
                .ToListAsync(ct)
            : [];
        return TypedResults.Ok(new TeamResponse(name, members, invites));
    }

    private static async Task<NoContent> Save(SaveTeamRequest request, CurrentUser me, AppDbContext db, TimeProvider clock, CancellationToken ct)
    {
        var team = await db.Teams.SingleAsync(t => t.Id == me.TeamId, ct);
        var name = request.Name.Trim();
        if (team.Name != name)
        {
            team.Name = name;
            db.Log(me.TeamId, me.Name, ActivityKind.TeamRenamed, name, clock.GetUtcNow().UtcDateTime);
            await db.SaveChangesAsync(ct);
        }

        return TypedResults.NoContent();
    }

    private static async Task<Results<Ok<InviteCreated>, ValidationProblem>> Invite(
        InviteRequest request, CurrentUser me, AppDbContext db, Mailbox mailbox, IConfiguration config, TimeProvider clock, CancellationToken ct)
    {
        var email = User.NormalizeEmail(request.Email);
        if (await db.Users.AnyAsync(u => u.Email == email, ct))
        {
            return AuthEndpoints.EmailTaken();
        }

        var now = clock.GetUtcNow().UtcDateTime;
        var secret = Secret.Create();
        // Inviting the same address again replaces the first link.
        db.Invites.RemoveRange(await db.Invites.Where(i => i.TeamId == me.TeamId && i.Email == email).ToListAsync(ct));
        db.Invites.Add(new Invite
        {
            TeamId = me.TeamId,
            Email = email,
            Role = request.Role,
            SecretHash = Secret.Hash(secret),
            ExpiresAt = now + InviteTime,
        });
        db.Log(me.TeamId, me.Name, ActivityKind.MemberInvited, email, now);
        await db.SaveChangesAsync(ct);

        var link = $"{config["WebUrl"]}/join/{secret}";
        var team = await db.Teams.Where(t => t.Id == me.TeamId).Select(t => t.Name).SingleAsync(ct);
        mailbox.Post(new Message(
            email,
            $"{me.Name} invited you to {team}",
            $"Hello,\n\n{me.Name} invited you to join {team}. Open this link to create your account. It works for 7 days:\n\n{link}"));
        return TypedResults.Ok(new InviteCreated(link));
    }

    private static async Task<Results<NoContent, NotFound>> CancelInvite(Guid id, CurrentUser me, AppDbContext db, CancellationToken ct) =>
        await db.Invites.Where(i => i.Id == id && i.TeamId == me.TeamId).ExecuteDeleteAsync(ct) == 0
            ? TypedResults.NotFound()
            : TypedResults.NoContent();

    private static async Task<Results<NoContent, NotFound, ProblemHttpResult>> ChangeRole(
        Guid id, ChangeRoleRequest request, CurrentUser me, AppDbContext db, TimeProvider clock, CancellationToken ct)
    {
        // SQLite lets one transaction write at a time, so two owners can't
        // step down at the same moment and leave the team without one.
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var member = await db.Users.SingleOrDefaultAsync(u => u.Id == id && u.TeamId == me.TeamId, ct);
        if (member is null)
        {
            return TypedResults.NotFound();
        }

        if (member.Role == request.Role)
        {
            return TypedResults.NoContent();
        }

        if (member.Role == Role.Owner && await IsLastOwner(db, member, ct))
        {
            return LastOwner();
        }

        member.Role = request.Role;
        db.Log(me.TeamId, me.Name, ActivityKind.RoleChanged, member.Name, clock.GetUtcNow().UtcDateTime);
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return TypedResults.NoContent();
    }

    /// <summary>A person belongs to one team, so leaving it deletes the account. Their projects stay.</summary>
    private static async Task<Results<NoContent, NotFound, ProblemHttpResult>> Remove(
        Guid id, CurrentUser me, AppDbContext db, TimeProvider clock, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var member = await db.Users.SingleOrDefaultAsync(u => u.Id == id && u.TeamId == me.TeamId, ct);
        if (member is null)
        {
            return TypedResults.NotFound();
        }

        if (member.Role == Role.Owner && await IsLastOwner(db, member, ct))
        {
            return LastOwner();
        }

        db.Users.Remove(member);
        db.Log(me.TeamId, me.Name, ActivityKind.MemberRemoved, member.Name, clock.GetUtcNow().UtcDateTime);
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return TypedResults.NoContent();
    }

    private static async Task<bool> IsLastOwner(AppDbContext db, User member, CancellationToken ct) =>
        !await db.Users.AnyAsync(u => u.TeamId == member.TeamId && u.Role == Role.Owner && u.Id != member.Id, ct);

    private static ProblemHttpResult LastOwner() => TypedResults.Problem(
        title: "A team needs an owner. Make someone else an owner first.",
        statusCode: StatusCodes.Status409Conflict);
}
