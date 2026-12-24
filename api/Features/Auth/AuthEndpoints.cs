using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Starter.Api.Data;

namespace Starter.Api.Features.Auth;

public record RegisterRequest(
    [Required, StringLength(100)] string Name,
    [Required, EmailAddress, StringLength(254)] string Email,
    [Required, StringLength(128, MinimumLength = 10)] string Password);

public record LoginRequest([Required] string Email, [Required, StringLength(128)] string Password);

public record UserResponse(Guid Id, string Name, string Email);

public static class AuthEndpoints
{
    private const int MaxFailedLogins = 5;
    private static readonly TimeSpan LockTime = TimeSpan.FromMinutes(5);

    // Checked when the email is unknown, so that answer takes as long as a
    // wrong password and doesn't reveal who has an account.
    private static readonly User Nobody = new() { Name = "", Email = "" };
    private static readonly string NobodysHash = new PasswordHasher<User>().HashPassword(Nobody, Guid.NewGuid().ToString());

    public static void MapAuth(this IEndpointRouteBuilder api)
    {
        var auth = api.MapGroup("/auth").WithTags("Auth");
        auth.MapPost("/register", Register);
        auth.MapPost("/login", Login);
        auth.MapPost("/logout", (Delegate)Logout);
        auth.MapGet("/me", Me).RequireAuthorization();
    }

    public static Guid Id(this ClaimsPrincipal user) => Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private static async Task<Results<Ok<UserResponse>, ValidationProblem>> Register(
        RegisterRequest request, AppDbContext db, IPasswordHasher<User> hasher, HttpContext http, CancellationToken ct)
    {
        var email = User.NormalizeEmail(request.Email);
        if (await db.Users.AnyAsync(u => u.Email == email, ct))
        {
            return EmailTaken();
        }

        var user = new User { Name = request.Name.Trim(), Email = email };
        user.PasswordHash = hasher.HashPassword(user, request.Password);
        db.Users.Add(user);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException) when (db.Users.Any(u => u.Email == email))
        {
            // Two requests with the same email at once: the unique index let one in.
            return EmailTaken();
        }

        await SignIn(http, user);
        return TypedResults.Ok(ToResponse(user));
    }

    private static async Task<Results<Ok<UserResponse>, ProblemHttpResult>> Login(
        LoginRequest request, AppDbContext db, IPasswordHasher<User> hasher, TimeProvider clock, HttpContext http, CancellationToken ct)
    {
        var email = User.NormalizeEmail(request.Email);
        var user = await db.Users.SingleOrDefaultAsync(u => u.Email == email, ct);
        var now = clock.GetUtcNow().UtcDateTime;

        var result = hasher.VerifyHashedPassword(user ?? Nobody, user?.PasswordHash ?? NobodysHash, request.Password);
        if (user is null || user.LockedUntil > now)
        {
            return WrongLogin();
        }

        if (result == PasswordVerificationResult.Failed)
        {
            user.FailedLogins++;
            if (user.FailedLogins >= MaxFailedLogins)
            {
                user.FailedLogins = 0;
                user.LockedUntil = now + LockTime;
            }

            await db.SaveChangesAsync(ct);
            return WrongLogin();
        }

        user.FailedLogins = 0;
        user.LockedUntil = null;
        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = hasher.HashPassword(user, request.Password);
        }

        await db.SaveChangesAsync(ct);
        await SignIn(http, user);
        return TypedResults.Ok(ToResponse(user));
    }

    private static async Task<NoContent> Logout(HttpContext http)
    {
        await http.SignOutAsync();
        return TypedResults.NoContent();
    }

    private static async Task<Results<Ok<UserResponse>, UnauthorizedHttpResult>> Me(
        ClaimsPrincipal principal, AppDbContext db, CancellationToken ct)
    {
        var id = principal.Id();
        var user = await db.Users.AsNoTracking().SingleOrDefaultAsync(u => u.Id == id, ct);
        return user is null ? TypedResults.Unauthorized() : TypedResults.Ok(ToResponse(user));
    }

    private static ValidationProblem EmailTaken() => TypedResults.ValidationProblem(new Dictionary<string, string[]>
    {
        ["email"] = ["An account with this email already exists."],
    });

    private static ProblemHttpResult WrongLogin() => TypedResults.Problem(
        title: "The email or password is wrong, or there were too many tries. Check both, or wait 5 minutes.",
        statusCode: StatusCodes.Status401Unauthorized);

    private static Task SignIn(HttpContext http, User user) => http.SignInAsync(
        new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())],
            CookieAuthenticationDefaults.AuthenticationScheme)),
        new AuthenticationProperties { IsPersistent = true });

    private static UserResponse ToResponse(User user) => new(user.Id, user.Name, user.Email);
}
