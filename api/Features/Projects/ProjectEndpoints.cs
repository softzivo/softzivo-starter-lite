using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Starter.Api.Data;
using Starter.Api.Features.Auth;

namespace Starter.Api.Features.Projects;

public record SaveProjectRequest(
    [Required, StringLength(120)] string Name,
    [StringLength(1000)] string? Note,
    ProjectStatus Status,
    DateOnly? DueOn,
    Guid? LeadId);

public record ProjectResponse(
    Guid Id, string Name, string Note, ProjectStatus Status, DateOnly? DueOn, Guid? LeadId, string? Lead,
    int Tasks, int TasksDone, DateTime CreatedAt);

public record ProjectPage(IReadOnlyList<ProjectResponse> Items, int Page, int Pages, int Total);

public record ProjectDetails(ProjectResponse Project, IReadOnlyList<TaskResponse> Tasks);

public record SaveTaskRequest([Required, StringLength(200)] string Title, bool Done);

public record TaskResponse(Guid Id, string Title, bool Done);

/// <summary>
/// The example module. Copy this folder to add your own: a request, a
/// response, and one method per endpoint. Every query starts from
/// <see cref="Ours"/>, so nobody can reach another team's rows by guessing an id.
/// </summary>
public static class ProjectEndpoints
{
    private const int PageSize = 10;

    /// <summary>Used by the overview too, so a project looks the same everywhere.</summary>
    public static readonly Expression<Func<Project, ProjectResponse>> ToResponse = p => new ProjectResponse(
        p.Id, p.Name, p.Note, p.Status, p.DueOn, p.LeadId, p.Lead == null ? null : p.Lead.Name,
        p.Tasks.Count, p.Tasks.Count(t => t.DoneAt != null), p.CreatedAt);

    public static void MapProjects(this IEndpointRouteBuilder api)
    {
        var projects = api.MapGroup("/projects").WithTags("Projects").RequireAuthorization();
        projects.MapGet("/", List);
        projects.MapPost("/", Create);
        projects.MapGet("/{id:guid}", Read);
        projects.MapPut("/{id:guid}", Update);
        projects.MapDelete("/{id:guid}", Delete).OwnersOnly();
        projects.MapPost("/{id:guid}/tasks", AddTask);
        projects.MapPut("/{id:guid}/tasks/{taskId:guid}", UpdateTask);
        projects.MapDelete("/{id:guid}/tasks/{taskId:guid}", DeleteTask);
    }

    private static async Task<Ok<ProjectPage>> List(
        CurrentUser me, AppDbContext db, CancellationToken ct,
        [Range(1, 100_000)] int page = 1,
        [AllowedValues(null, "planned", "active", "done")] string? status = null, [StringLength(120)] string? search = null)
    {
        var found = Ours(db, me);
        if (Enum.TryParse<ProjectStatus>(status, ignoreCase: true, out var wanted))
        {
            found = found.Where(p => p.Status == wanted);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            // Lowercase works for A to Z only: SQLite leaves letters such as É as they are.
            var words = search.Trim().ToLowerInvariant();
            found = found.Where(p => p.Name.ToLower().Contains(words) || p.Note.ToLower().Contains(words));
        }

        var total = await found.CountAsync(ct);
        var items = await found
            .OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .Select(ToResponse)
            .ToListAsync(ct);

        return TypedResults.Ok(new ProjectPage(items, page, Math.Max(1, (total + PageSize - 1) / PageSize), total));
    }

    private static async Task<Results<Ok<ProjectDetails>, NotFound>> Read(Guid id, CurrentUser me, AppDbContext db, CancellationToken ct)
    {
        var project = await Ours(db, me).Where(p => p.Id == id).Select(ToResponse).SingleOrDefaultAsync(ct);
        if (project is null)
        {
            return TypedResults.NotFound();
        }

        var tasks = await db.Tasks
            .Where(t => t.ProjectId == id)
            .OrderBy(t => t.CreatedAt).ThenBy(t => t.Id)
            .Select(t => new TaskResponse(t.Id, t.Title, t.DoneAt != null))
            .ToListAsync(ct);
        return TypedResults.Ok(new ProjectDetails(project, tasks));
    }

    private static async Task<Results<Created<ProjectResponse>, ValidationProblem>> Create(
        SaveProjectRequest request, CurrentUser me, AppDbContext db, TimeProvider clock, CancellationToken ct)
    {
        if (!await IsInTeam(db, me, request.LeadId, ct))
        {
            return UnknownLead();
        }

        var project = new Project
        {
            TeamId = me.TeamId,
            LeadId = request.LeadId,
            Name = request.Name.Trim(),
            Note = request.Note?.Trim() ?? "",
            Status = request.Status,
            DueOn = request.DueOn,
            CreatedAt = clock.GetUtcNow().UtcDateTime,
        };
        db.Projects.Add(project);
        db.Log(me.TeamId, me.Name, ActivityKind.ProjectCreated, project.Name, project.CreatedAt);
        await db.SaveChangesAsync(ct);
        return TypedResults.Created($"/api/projects/{project.Id}", await Ours(db, me).Where(p => p.Id == project.Id).Select(ToResponse).SingleAsync(ct));
    }

    private static async Task<Results<NoContent, NotFound, ValidationProblem>> Update(
        Guid id, SaveProjectRequest request, CurrentUser me, AppDbContext db, TimeProvider clock, CancellationToken ct)
    {
        var project = await Ours(db, me).SingleOrDefaultAsync(p => p.Id == id, ct);
        if (project is null)
        {
            return TypedResults.NotFound();
        }

        if (!await IsInTeam(db, me, request.LeadId, ct))
        {
            return UnknownLead();
        }

        if (request.Status == ProjectStatus.Done && project.Status != ProjectStatus.Done)
        {
            db.Log(me.TeamId, me.Name, ActivityKind.ProjectFinished, request.Name.Trim(), clock.GetUtcNow().UtcDateTime);
        }

        project.Name = request.Name.Trim();
        project.Note = request.Note?.Trim() ?? "";
        project.Status = request.Status;
        project.DueOn = request.DueOn;
        project.LeadId = request.LeadId;
        await db.SaveChangesAsync(ct);
        return TypedResults.NoContent();
    }

    private static async Task<Results<NoContent, NotFound>> Delete(
        Guid id, CurrentUser me, AppDbContext db, TimeProvider clock, CancellationToken ct)
    {
        var project = await Ours(db, me).SingleOrDefaultAsync(p => p.Id == id, ct);
        if (project is null)
        {
            return TypedResults.NotFound();
        }

        db.Projects.Remove(project);
        db.Log(me.TeamId, me.Name, ActivityKind.ProjectDeleted, project.Name, clock.GetUtcNow().UtcDateTime);
        await db.SaveChangesAsync(ct);
        return TypedResults.NoContent();
    }

    private static async Task<Results<Created<TaskResponse>, NotFound>> AddTask(
        Guid id, SaveTaskRequest request, CurrentUser me, AppDbContext db, TimeProvider clock, CancellationToken ct)
    {
        if (!await Ours(db, me).AnyAsync(p => p.Id == id, ct))
        {
            return TypedResults.NotFound();
        }

        var now = clock.GetUtcNow().UtcDateTime;
        var task = new ProjectTask { ProjectId = id, Title = request.Title.Trim(), CreatedAt = now, DoneAt = request.Done ? now : null };
        db.Tasks.Add(task);
        await db.SaveChangesAsync(ct);
        return TypedResults.Created($"/api/projects/{id}/tasks/{task.Id}", new TaskResponse(task.Id, task.Title, request.Done));
    }

    private static async Task<Results<NoContent, NotFound>> UpdateTask(
        Guid id, Guid taskId, SaveTaskRequest request, CurrentUser me, AppDbContext db, TimeProvider clock, CancellationToken ct)
    {
        var task = await OurTasks(db, me, id).SingleOrDefaultAsync(t => t.Id == taskId, ct);
        if (task is null)
        {
            return TypedResults.NotFound();
        }

        task.Title = request.Title.Trim();
        if (request.Done && task.DoneAt is null)
        {
            task.DoneAt = clock.GetUtcNow().UtcDateTime;
            db.Log(me.TeamId, me.Name, ActivityKind.TaskFinished, task.Title, task.DoneAt.Value);
        }
        else if (!request.Done)
        {
            task.DoneAt = null;
        }

        await db.SaveChangesAsync(ct);
        return TypedResults.NoContent();
    }

    private static async Task<Results<NoContent, NotFound>> DeleteTask(
        Guid id, Guid taskId, CurrentUser me, AppDbContext db, CancellationToken ct) =>
        await OurTasks(db, me, id).Where(t => t.Id == taskId).ExecuteDeleteAsync(ct) == 0
            ? TypedResults.NotFound()
            : TypedResults.NoContent();

    private static IQueryable<Project> Ours(AppDbContext db, CurrentUser me)
    {
        var teamId = me.TeamId;
        return db.Projects.Where(p => p.TeamId == teamId);
    }

    private static IQueryable<ProjectTask> OurTasks(AppDbContext db, CurrentUser me, Guid projectId) =>
        db.Tasks.Where(t => t.ProjectId == projectId && Ours(db, me).Any(p => p.Id == projectId));

    private static async Task<bool> IsInTeam(AppDbContext db, CurrentUser me, Guid? userId, CancellationToken ct) =>
        userId is null || await db.Users.AnyAsync(u => u.Id == userId && u.TeamId == me.TeamId, ct);

    private static ValidationProblem UnknownLead() => TypedResults.ValidationProblem(new Dictionary<string, string[]>
    {
        ["leadId"] = ["This person is not in your team any more. Choose someone else."],
    });
}
