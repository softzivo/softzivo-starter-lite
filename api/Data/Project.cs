namespace Starter.Api.Data;

public enum ProjectStatus
{
    Planned,
    Active,
    Done,
}

public class Project
{
    public Guid Id { get; init; } = Guid.CreateVersion7();

    public Guid TeamId { get; init; }

    /// <summary>The person to ask about it. Empty when that person has left the team.</summary>
    public Guid? LeadId { get; set; }

    public User? Lead { get; init; }

    public required string Name { get; set; }

    public string Note { get; set; } = "";

    public ProjectStatus Status { get; set; }

    public DateOnly? DueOn { get; set; }

    public DateTime CreatedAt { get; init; }

    public List<ProjectTask> Tasks { get; init; } = [];
}

public class ProjectTask
{
    public Guid Id { get; init; } = Guid.CreateVersion7();

    public Guid ProjectId { get; init; }

    public required string Title { get; set; }

    /// <summary>Empty while the task is open.</summary>
    public DateTime? DoneAt { get; set; }

    public DateTime CreatedAt { get; init; }
}
