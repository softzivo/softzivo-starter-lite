using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Starter.Api.Data;
using Starter.Api.Features.Auth;

namespace Starter.Api.Features.Account;

public record SaveAccountRequest([Required, StringLength(100)] string Name);

public record ChangePasswordRequest(
    [Required, StringLength(128)] string CurrentPassword,
    [Required, StringLength(128, MinimumLength = 10)] string NewPassword);

public static class AccountEndpoints
{
    public static void MapAccount(this IEndpointRouteBuilder api)
    {
        var account = api.MapGroup("/account").WithTags("Account").RequireAuthorization();
        account.MapPut("/", Save);
        account.MapPut("/password", ChangePassword);
    }

    private static async Task<NoContent> Save(SaveAccountRequest request, CurrentUser me, AppDbContext db, CancellationToken ct)
    {
        await db.Users.Where(u => u.Id == me.Id).ExecuteUpdateAsync(u => u.SetProperty(x => x.Name, request.Name.Trim()), ct);
        return TypedResults.NoContent();
    }

    private static async Task<Results<NoContent, ValidationProblem>> ChangePassword(
        ChangePasswordRequest request, CurrentUser me, AppDbContext db, IPasswordHasher<User> hasher, HttpContext http, CancellationToken ct)
    {
        var user = await db.Users.SingleAsync(u => u.Id == me.Id, ct);
        if (hasher.VerifyHashedPassword(user, user.PasswordHash, request.CurrentPassword) == PasswordVerificationResult.Failed)
        {
            return TypedResults.ValidationProblem(new Dictionary<string, string[]>
            {
                ["currentPassword"] = ["This is not your current password."],
            });
        }

        user.PasswordHash = hasher.HashPassword(user, request.NewPassword);
        // Signs out every other device. This one gets a new cookie.
        user.SessionStamp = Guid.NewGuid();
        await db.SaveChangesAsync(ct);
        await Session.SignIn(http, user);
        return TypedResults.NoContent();
    }
}
