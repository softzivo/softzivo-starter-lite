using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Starter.Api.Data;
using Starter.Api.Features.Auth;
using Starter.Api.Features.Projects;

namespace Starter.Api.Features.Overview;

public record OverviewResponse(
    int Planned, int Active, int Done, int OpenTasks, int Overdue,
    IReadOnlyList<WeekCount> Weeks, IReadOnlyList<ProjectResponse> Next);

/// <summary>Tasks finished in the seven days that start on <paramref name="From"/>.</summary>
public record WeekCount(DateOnly From, int Finished);

public static class OverviewEndpoints
{
    private const int Weeks = 8;

    public static void MapOverview(this IEndpointRouteBuilder api)
    {
        var overview = api.MapGroup("/overview").WithTags("Overview").RequireAuthorization();
        overview.MapGet("/", Read);
        overview.MapPost("/samples", AddSamples).OwnersOnly();
    }

    private static async Task<Ok<OverviewResponse>> Read(CurrentUser me, AppDbContext db, TimeProvider clock, CancellationToken ct)
    {
        var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        var teamId = me.TeamId;
        var projects = db.Projects.Where(p => p.TeamId == teamId);
        var tasks = db.Tasks.Where(t => projects.Any(p => p.Id == t.ProjectId));

        var counts = await projects.GroupBy(p => p.Status).Select(g => new { g.Key, Count = g.Count() }).ToDictionaryAsync(g => g.Key, g => g.Count, ct);
        var openProjects = projects.Where(p => p.Status != ProjectStatus.Done);

        var firstDay = today.AddDays(-7 * Weeks + 1);
        var start = firstDay.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var finished = await tasks.Where(t => t.DoneAt >= start).Select(t => t.DoneAt!.Value).ToListAsync(ct);
        var weeks = Enumerable.Range(0, Weeks).Select(i =>
        {
            var from = firstDay.AddDays(7 * i);
            var count = finished.Count(at => DateOnly.FromDateTime(at) >= from && DateOnly.FromDateTime(at) < from.AddDays(7));
            return new WeekCount(from, count);
        });

        return TypedResults.Ok(new OverviewResponse(
            counts.GetValueOrDefault(ProjectStatus.Planned),
            counts.GetValueOrDefault(ProjectStatus.Active),
            counts.GetValueOrDefault(ProjectStatus.Done),
            await tasks.CountAsync(t => t.DoneAt == null, ct),
            await openProjects.CountAsync(p => p.DueOn < today, ct),
            weeks.ToList(),
            await openProjects.Where(p => p.DueOn != null).OrderBy(p => p.DueOn).Take(5).Select(ProjectEndpoints.ToResponse).ToListAsync(ct)));
    }

    /// <summary>Fills an empty team, so a new user sees what the app looks like in use.</summary>
    private static async Task<Results<NoContent, ProblemHttpResult>> AddSamples(CurrentUser me, AppDbContext db, TimeProvider clock, CancellationToken ct)
    {
        if (await db.Projects.AnyAsync(p => p.TeamId == me.TeamId, ct))
        {
            return TypedResults.Problem(title: "Your team already has projects.", statusCode: StatusCodes.Status409Conflict);
        }

        SampleData.Add(db, me.Value, clock.GetUtcNow().UtcDateTime);
        await db.SaveChangesAsync(ct);
        return TypedResults.NoContent();
    }
}
