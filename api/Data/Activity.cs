namespace Starter.Api.Data;

public enum ActivityKind
{
    TeamCreated,
    TeamRenamed,
    MemberInvited,
    MemberJoined,
    MemberRemoved,
    RoleChanged,
    ProjectCreated,
    ProjectFinished,
    ProjectDeleted,
    TaskFinished,
}

/// <summary>
/// One line in the team's history. It keeps names as text, so the history
/// still makes sense after a person or a project is gone.
/// </summary>
public class Activity
{
    public Guid Id { get; init; } = Guid.CreateVersion7();

    public Guid TeamId { get; init; }

    public ActivityKind Kind { get; init; }

    public required string Actor { get; init; }

    public required string Subject { get; init; }

    public DateTime At { get; init; }
}
