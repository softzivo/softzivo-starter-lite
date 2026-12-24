using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Starter.Api.Data;
using Starter.Api.Features.Auth;

namespace Starter.Api.Features.Projects;

public record SaveProjectRequest(
    [Required, StringLength(120)] string Name,
    [StringLength(1000)] string? Note,
    bool Done);

public record ProjectResponse(Guid Id, string Name, string Note, bool Done, DateTime CreatedAt);

public record ProjectPage(IReadOnlyList<ProjectResponse> Items, int Page, int Pages, int Total);

/// <summary>
/// The example module. Copy this folder to add your own: a request, a
/// response, and one method per endpoint. Every query filters by the
/// signed-in user, so nobody can reach another user's rows by guessing an id.
/// </summary>
public static class ProjectEndpoints
{
    private const int PageSize = 10;

    public static void MapProjects(this IEndpointRouteBuilder api)
    {
        var projects = api.MapGroup("/projects").WithTags("Projects").RequireAuthorization();
        projects.MapGet("/", List);
        projects.MapPost("/", Create);
        projects.MapPut("/{id:guid}", Update);
        projects.MapDelete("/{id:guid}", Delete);
    }

    private static async Task<Ok<ProjectPage>> List(
        ClaimsPrincipal user, AppDbContext db, CancellationToken ct, [Range(1, 100_000)] int page = 1)
    {
        var mine = Mine(db, user);
        var total = await mine.CountAsync(ct);
        var items = await mine
            .OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .Select(p => new ProjectResponse(p.Id, p.Name, p.Note, p.Done, p.CreatedAt))
            .ToListAsync(ct);

        return TypedResults.Ok(new ProjectPage(items, page, Math.Max(1, (total + PageSize - 1) / PageSize), total));
    }

    private static async Task<Created<ProjectResponse>> Create(
        SaveProjectRequest request, ClaimsPrincipal user, AppDbContext db, TimeProvider clock, CancellationToken ct)
    {
        var project = new Project
        {
            OwnerId = user.Id(),
            Name = request.Name.Trim(),
            Note = request.Note?.Trim() ?? "",
            Done = request.Done,
            CreatedAt = clock.GetUtcNow().UtcDateTime,
        };
        db.Projects.Add(project);
        await db.SaveChangesAsync(ct);
        return TypedResults.Created($"/api/projects/{project.Id}", ToResponse(project));
    }

    private static async Task<Results<Ok<ProjectResponse>, NotFound>> Update(
        Guid id, SaveProjectRequest request, ClaimsPrincipal user, AppDbContext db, CancellationToken ct)
    {
        var project = await Mine(db, user).SingleOrDefaultAsync(p => p.Id == id, ct);
        if (project is null)
        {
            return TypedResults.NotFound();
        }

        project.Name = request.Name.Trim();
        project.Note = request.Note?.Trim() ?? "";
        project.Done = request.Done;
        await db.SaveChangesAsync(ct);
        return TypedResults.Ok(ToResponse(project));
    }

    private static async Task<Results<NoContent, NotFound>> Delete(
        Guid id, ClaimsPrincipal user, AppDbContext db, CancellationToken ct) =>
        await Mine(db, user).Where(p => p.Id == id).ExecuteDeleteAsync(ct) == 0
            ? TypedResults.NotFound()
            : TypedResults.NoContent();

    private static IQueryable<Project> Mine(AppDbContext db, ClaimsPrincipal user)
    {
        var ownerId = user.Id();
        return db.Projects.Where(p => p.OwnerId == ownerId);
    }

    private static ProjectResponse ToResponse(Project p) => new(p.Id, p.Name, p.Note, p.Done, p.CreatedAt);
}
