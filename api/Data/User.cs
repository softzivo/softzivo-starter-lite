namespace Starter.Api.Data;

public class User
{
    public Guid Id { get; init; } = Guid.CreateVersion7();

    public required string Name { get; set; }

    /// <summary>Always stored trimmed and lowercase, see <see cref="NormalizeEmail"/>.</summary>
    public required string Email { get; set; }

    public string PasswordHash { get; set; } = "";

    public int FailedLogins { get; set; }

    public DateTime? LockedUntil { get; set; }

    public static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}
