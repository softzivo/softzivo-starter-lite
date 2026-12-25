namespace Starter.Api.Data;

public class Team
{
    public Guid Id { get; init; } = Guid.CreateVersion7();

    public required string Name { get; set; }

    public DateTime CreatedAt { get; init; }
}

public class Invite
{
    public Guid Id { get; init; } = Guid.CreateVersion7();

    public Guid TeamId { get; init; }

    public required string Email { get; init; }

    public Role Role { get; init; }

    /// <summary>The hash of the secret in the invite link, never the secret itself.</summary>
    public required string SecretHash { get; init; }

    public DateTime ExpiresAt { get; init; }
}
