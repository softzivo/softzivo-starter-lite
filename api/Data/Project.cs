namespace Starter.Api.Data;

public class Project
{
    public Guid Id { get; init; } = Guid.CreateVersion7();

    public Guid OwnerId { get; init; }

    public required string Name { get; set; }

    public string Note { get; set; } = "";

    public bool Done { get; set; }

    public DateTime CreatedAt { get; init; }
}
