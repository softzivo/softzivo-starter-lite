using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Starter.Api.Data;
using Starter.Api.Features.Auth;

namespace Starter.Api.Features.Activity;

public record ActivityResponse(Guid Id, ActivityKind Kind, string Actor, string Subject, DateTime At);

public record ActivityPage(IReadOnlyList<ActivityResponse> Items, int Page, int Pages);

public static class ActivityEndpoints
{
    public static void MapActivity(this IEndpointRouteBuilder api) =>
        api.MapGet("/activity", List).WithTags("Activity").RequireAuthorization();

    private static async Task<Ok<ActivityPage>> List(
        CurrentUser me, AppDbContext db, CancellationToken ct, [Range(1, 100_000)] int page = 1, [Range(1, 50)] int size = 20)
    {
        var ours = db.Activities.Where(a => a.TeamId == me.TeamId);
        var total = await ours.CountAsync(ct);
        var items = await ours
            .OrderByDescending(a => a.At).ThenByDescending(a => a.Id)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(a => new ActivityResponse(a.Id, a.Kind, a.Actor, a.Subject, a.At))
            .ToListAsync(ct);
        return TypedResults.Ok(new ActivityPage(items, page, Math.Max(1, (total + size - 1) / size)));
    }
}
