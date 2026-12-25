namespace Starter.Api.Data;

public enum Role
{
    Member,
    Owner,
}

public class User
{
    public Guid Id { get; init; } = Guid.CreateVersion7();

    /// <summary>Everyone belongs to exactly one team.</summary>
    public Guid TeamId { get; init; }

    public Role Role { get; set; }

    public required string Name { get; set; }

    /// <summary>Always stored trimmed and lowercase, see <see cref="NormalizeEmail"/>.</summary>
    public required string Email { get; set; }

    public string PasswordHash { get; set; } = "";

    /// <summary>
    /// Part of the login cookie. A new value signs the user out on every
    /// device, which is what a changed password should do.
    /// </summary>
    public Guid SessionStamp { get; set; } = Guid.NewGuid();

    public int FailedLogins { get; set; }

    public DateTime? LockedUntil { get; set; }

    /// <summary>The hash of the secret in the reset link, never the secret itself.</summary>
    public string? ResetHash { get; set; }

    public DateTime? ResetExpiresAt { get; set; }

    public DateTime CreatedAt { get; init; }

    public static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}
