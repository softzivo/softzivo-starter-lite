using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Starter.Api.Data;
using Starter.Api.Email;

namespace Starter.Api.Features.Auth;

public record RegisterRequest(
    [Required, StringLength(100)] string Name,
    [Required, EmailAddress, StringLength(254)] string Email,
    [Required, StringLength(128, MinimumLength = 10)] string Password);

public record JoinRequest(
    [Required, StringLength(100)] string Secret,
    [Required, StringLength(100)] string Name,
    [Required, StringLength(128, MinimumLength = 10)] string Password);

public record LoginRequest([Required] string Email, [Required, StringLength(128)] string Password);

public record ForgotRequest([Required, EmailAddress, StringLength(254)] string Email);

public record ResetRequest(
    [Required, StringLength(100)] string Secret,
    [Required, StringLength(128, MinimumLength = 10)] string Password);

public record UserResponse(Guid Id, string Name, string Email, Role Role, string Team);

public record InviteResponse(string Team, string Email);

public static class AuthEndpoints
{
    private const int MaxFailedLogins = 5;
    private static readonly TimeSpan LockTime = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan ResetTime = TimeSpan.FromHours(1);

    // Checked when the email is unknown, so that answer takes as long as a
    // wrong password and doesn't reveal who has an account.
    private static readonly User Nobody = new() { Name = "", Email = "" };
    private static readonly string NobodysHash = new PasswordHasher<User>().HashPassword(Nobody, Guid.NewGuid().ToString());

    public static void MapAuth(this IEndpointRouteBuilder api)
    {
        var auth = api.MapGroup("/auth").WithTags("Auth");
        auth.MapPost("/register", Register);
        auth.MapGet("/invites/{secret}", ReadInvite);
        auth.MapPost("/join", Join);
        auth.MapPost("/login", Login);
        auth.MapPost("/forgot", Forgot);
        auth.MapPost("/reset", Reset);
        auth.MapPost("/logout", (Delegate)Logout);
        auth.MapGet("/me", Me).RequireAuthorization();
    }

    /// <summary>A new account starts its own team and owns it.</summary>
    private static async Task<Results<NoContent, ValidationProblem>> Register(
        RegisterRequest request, AppDbContext db, IPasswordHasher<User> hasher, TimeProvider clock, HttpContext http, CancellationToken ct)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var name = request.Name.Trim();
        var team = new Data.Team { Name = $"{name[..Math.Min(name.Length, 90)]}’s team", CreatedAt = now };
        db.Teams.Add(team);
        db.Log(team.Id, name, ActivityKind.TeamCreated, team.Name, now);
        return await AddUser(team.Id, Role.Owner, name, request.Email, request.Password, db, hasher, now, http, ct);
    }

    private static async Task<Results<Ok<InviteResponse>, NotFound>> ReadInvite(
        string secret, AppDbContext db, TimeProvider clock, CancellationToken ct)
    {
        var invite = await FindInvite(db, secret, clock, ct);
        if (invite is null)
        {
            return TypedResults.NotFound();
        }

        var team = await db.Teams.SingleAsync(t => t.Id == invite.TeamId, ct);
        return TypedResults.Ok(new InviteResponse(team.Name, invite.Email));
    }

    private static async Task<Results<NoContent, ValidationProblem, ProblemHttpResult>> Join(
        JoinRequest request, AppDbContext db, IPasswordHasher<User> hasher, TimeProvider clock, HttpContext http, CancellationToken ct)
    {
        var invite = await FindInvite(db, request.Secret, clock, ct);
        if (invite is null)
        {
            return OldLink("Ask the team for a new invite.");
        }

        var now = clock.GetUtcNow().UtcDateTime;
        var name = request.Name.Trim();
        db.Invites.Remove(invite);
        db.Log(invite.TeamId, name, ActivityKind.MemberJoined, name, now);
        // The email comes from the invite, so the link can't be used for another address.
        var result = await AddUser(invite.TeamId, invite.Role, name, invite.Email, request.Password, db, hasher, now, http, ct);
        return result.Result is ValidationProblem problem ? problem : TypedResults.NoContent();
    }

    private static async Task<Results<NoContent, ProblemHttpResult>> Login(
        LoginRequest request, AppDbContext db, IPasswordHasher<User> hasher, TimeProvider clock, HttpContext http, CancellationToken ct)
    {
        var email = User.NormalizeEmail(request.Email);
        var user = await db.Users.SingleOrDefaultAsync(u => u.Email == email, ct);
        var now = clock.GetUtcNow().UtcDateTime;

        var result = hasher.VerifyHashedPassword(user ?? Nobody, user?.PasswordHash ?? NobodysHash, request.Password);
        if (user is null || user.LockedUntil > now)
        {
            return WrongLogin();
        }

        if (result == PasswordVerificationResult.Failed)
        {
            user.FailedLogins++;
            if (user.FailedLogins >= MaxFailedLogins)
            {
                user.FailedLogins = 0;
                user.LockedUntil = now + LockTime;
            }

            await db.SaveChangesAsync(ct);
            return WrongLogin();
        }

        user.FailedLogins = 0;
        user.LockedUntil = null;
        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = hasher.HashPassword(user, request.Password);
        }

        await db.SaveChangesAsync(ct);
        await Session.SignIn(http, user);
        return TypedResults.NoContent();
    }

    /// <summary>Always the same answer, so it doesn't reveal who has an account.</summary>
    private static async Task<NoContent> Forgot(
        ForgotRequest request, AppDbContext db, Mailbox mailbox, IConfiguration config, TimeProvider clock, CancellationToken ct)
    {
        var email = User.NormalizeEmail(request.Email);
        var user = await db.Users.SingleOrDefaultAsync(u => u.Email == email, ct);
        if (user is not null)
        {
            var secret = Secret.Create();
            user.ResetHash = Secret.Hash(secret);
            user.ResetExpiresAt = clock.GetUtcNow().UtcDateTime + ResetTime;
            await db.SaveChangesAsync(ct);
            mailbox.Post(new Message(
                user.Email,
                "Choose a new password",
                $"Hello {user.Name},\n\nOpen this link to choose a new password. It works for one hour:\n\n{config["WebUrl"]}/reset/{secret}\n\nIf you didn’t ask for this, you can ignore this email."));
        }

        return TypedResults.NoContent();
    }

    private static async Task<Results<NoContent, ProblemHttpResult>> Reset(
        ResetRequest request, AppDbContext db, IPasswordHasher<User> hasher, TimeProvider clock, HttpContext http, CancellationToken ct)
    {
        var hash = Secret.Hash(request.Secret);
        var user = await db.Users.SingleOrDefaultAsync(u => u.ResetHash == hash, ct);
        if (user is null || user.ResetExpiresAt < clock.GetUtcNow().UtcDateTime)
        {
            return OldLink("Ask for a new one on the login page.");
        }

        user.ResetHash = null;
        user.ResetExpiresAt = null;
        user.FailedLogins = 0;
        user.LockedUntil = null;
        user.PasswordHash = hasher.HashPassword(user, request.Password);
        user.SessionStamp = Guid.NewGuid();
        await db.SaveChangesAsync(ct);
        await Session.SignIn(http, user);
        return TypedResults.NoContent();
    }

    private static async Task<NoContent> Logout(HttpContext http)
    {
        await http.SignOutAsync();
        return TypedResults.NoContent();
    }

    private static async Task<Ok<UserResponse>> Me(CurrentUser me, AppDbContext db, CancellationToken ct)
    {
        var team = await db.Teams.Where(t => t.Id == me.TeamId).Select(t => t.Name).SingleAsync(ct);
        return TypedResults.Ok(new UserResponse(me.Id, me.Name, me.Value.Email, me.Value.Role, team));
    }

    private static async Task<Results<NoContent, ValidationProblem>> AddUser(
        Guid teamId, Role role, string name, string email, string password,
        AppDbContext db, IPasswordHasher<User> hasher, DateTime now, HttpContext http, CancellationToken ct)
    {
        email = User.NormalizeEmail(email);
        if (await db.Users.AnyAsync(u => u.Email == email, ct))
        {
            return EmailTaken();
        }

        var user = new User { TeamId = teamId, Role = role, Name = name, Email = email, CreatedAt = now };
        user.PasswordHash = hasher.HashPassword(user, password);
        db.Users.Add(user);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException) when (db.Users.Any(u => u.Email == email))
        {
            // Two requests with the same email at once: the unique index let one in.
            return EmailTaken();
        }

        await Session.SignIn(http, user);
        return TypedResults.NoContent();
    }

    private static Task<Invite?> FindInvite(AppDbContext db, string secret, TimeProvider clock, CancellationToken ct)
    {
        var hash = Secret.Hash(secret);
        var now = clock.GetUtcNow().UtcDateTime;
        return db.Invites.SingleOrDefaultAsync(i => i.SecretHash == hash && i.ExpiresAt > now, ct);
    }

    public static ValidationProblem EmailTaken() => TypedResults.ValidationProblem(new Dictionary<string, string[]>
    {
        ["email"] = ["An account with this email already exists."],
    });

    private static ProblemHttpResult WrongLogin() => TypedResults.Problem(
        title: "The email or password is wrong, or there were too many tries. Check both, or wait 5 minutes.",
        statusCode: StatusCodes.Status401Unauthorized);

    private static ProblemHttpResult OldLink(string next) => TypedResults.Problem(
        title: $"This link is too old or was already used. {next}",
        statusCode: StatusCodes.Status400BadRequest);
}
