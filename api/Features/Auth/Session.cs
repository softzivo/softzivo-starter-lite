using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Starter.Api.Data;

namespace Starter.Api.Features.Auth;

/// <summary>
/// The signed-in user. Add it as a parameter to any endpoint. It is read from
/// the database on every request, so a changed role counts at once.
/// </summary>
public class CurrentUser
{
    private User? _user;

    public User Value
    {
        get => _user ?? throw new InvalidOperationException("Nobody is signed in. Does the endpoint call RequireAuthorization()?");
        set => _user = value;
    }

    public Guid Id => Value.Id;

    public Guid TeamId => Value.TeamId;

    public string Name => Value.Name;

    public bool IsOwner => Value.Role == Role.Owner;
}

public static class Session
{
    private const string StampClaim = "stamp";

    public static Task SignIn(HttpContext http, User user) => http.SignInAsync(
        new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), new Claim(StampClaim, user.SessionStamp.ToString())],
            CookieAuthenticationDefaults.AuthenticationScheme)),
        new AuthenticationProperties { IsPersistent = true });

    /// <summary>Runs for every request with a cookie, and refuses it when the user or the session is gone.</summary>
    public static async Task Check(CookieValidatePrincipalContext context)
    {
        var services = context.HttpContext.RequestServices;
        User? user = null;
        if (Guid.TryParse(context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
            && Guid.TryParse(context.Principal.FindFirstValue(StampClaim), out var stamp))
        {
            user = await services.GetRequiredService<AppDbContext>().Users.AsNoTracking()
                .SingleOrDefaultAsync(u => u.Id == id && u.SessionStamp == stamp, context.HttpContext.RequestAborted);
        }

        if (user is null)
        {
            context.RejectPrincipal();
            return;
        }

        services.GetRequiredService<CurrentUser>().Value = user;
    }

    /// <summary>Put this on endpoints that only an owner may use.</summary>
    public static RouteHandlerBuilder OwnersOnly(this RouteHandlerBuilder endpoint) => endpoint.AddEndpointFilter(
        async (context, next) => context.HttpContext.RequestServices.GetRequiredService<CurrentUser>().IsOwner
            ? await next(context)
            : TypedResults.Problem(title: "Only an owner of the team can do this.", statusCode: StatusCodes.Status403Forbidden));
}

/// <summary>Random values for links in emails. Only the hash is stored, so a copy of the database opens nothing.</summary>
public static class Secret
{
    public static string Create() => RandomNumberGenerator.GetHexString(48, lowercase: true);

    public static string Hash(string secret) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(secret)));
}
