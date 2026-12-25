using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Starter.Api.Tests;

public sealed class AuthTests : IDisposable
{
    private readonly TestApp _app = new();

    public void Dispose() => _app.Dispose();

    [Fact]
    public async Task Register_signs_the_user_in()
    {
        var client = await _app.SignedInClient("Ada@Example.com");

        var me = await client.GetFromJsonAsync<JsonElement>("/api/auth/me");

        Assert.Equal("ada@example.com", me.GetProperty("email").GetString());
        Assert.Equal("owner", me.GetProperty("role").GetString());
        Assert.False(me.TryGetProperty("passwordHash", out _));
    }

    [Fact]
    public async Task Me_needs_a_session()
    {
        var response = await _app.CreateClient().GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Invalid_fields_are_named_in_the_answer()
    {
        var response = await _app.CreateClient().PostAsJsonAsync(
            "/api/auth/register", new { name = "", email = "not-an-email", password = "short" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var errors = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("errors");
        Assert.Equal(["email", "name", "password"], errors.EnumerateObject().Select(e => e.Name).Order());
    }

    [Fact]
    public async Task An_email_can_register_once_in_any_case()
    {
        await _app.SignedInClient("ada@example.com");

        var response = await _app.CreateClient().PostAsJsonAsync(
            "/api/auth/register", new { name = "Ada", email = "ADA@example.com", password = TestApp.Password });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Logout_ends_the_session()
    {
        var client = await _app.SignedInClient("ada@example.com");

        await client.PostAsync("/api/auth/logout", null);

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/auth/me")).StatusCode);
    }

    [Fact]
    public async Task Five_wrong_passwords_lock_the_account()
    {
        await _app.SignedInClient("ada@example.com");
        var client = _app.CreateClient();
        Assert.Equal(HttpStatusCode.NoContent, await LogIn(client, TestApp.Password));

        for (var i = 0; i < 5; i++)
        {
            Assert.Equal(HttpStatusCode.Unauthorized, await LogIn(client, "wrong password"));
        }

        Assert.Equal(HttpStatusCode.Unauthorized, await LogIn(client, TestApp.Password));
    }

    [Fact]
    public async Task A_forgotten_password_can_be_replaced_once()
    {
        var oldSession = await _app.SignedInClient("ada@example.com");
        var client = _app.CreateClient();
        await client.PostAsJsonAsync("/api/auth/forgot", new { email = "Ada@example.com" });
        var email = await _app.NextEmail();
        var secret = email.Body.Split("/reset/")[1].Split('\n')[0];

        var first = await client.PostAsJsonAsync("/api/auth/reset", new { secret, password = "a brand new password" });
        var second = await client.PostAsJsonAsync("/api/auth/reset", new { secret, password = "yet another password" });

        Assert.Equal("ada@example.com", email.To);
        Assert.Equal(HttpStatusCode.NoContent, first.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, second.StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/auth/me")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await oldSession.GetAsync("/api/auth/me")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, await LogIn(client, TestApp.Password));
    }

    [Fact]
    public async Task Asking_for_a_reset_does_not_reveal_who_has_an_account()
    {
        var response = await _app.CreateClient().PostAsJsonAsync("/api/auth/forgot", new { email = "nobody@example.com" });

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(_app.NextEmail);
    }

    [Fact]
    public async Task A_new_password_signs_out_the_other_devices()
    {
        var laptop = await _app.SignedInClient("ada@example.com");
        var phone = _app.CreateClient();
        await LogIn(phone, TestApp.Password);

        var wrong = await laptop.PutAsJsonAsync("/api/account/password", new { currentPassword = "not my password", newPassword = "a brand new password" });
        var right = await laptop.PutAsJsonAsync("/api/account/password", new { currentPassword = TestApp.Password, newPassword = "a brand new password" });

        Assert.Equal(HttpStatusCode.BadRequest, wrong.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, right.StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await laptop.GetAsync("/api/auth/me")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await phone.GetAsync("/api/auth/me")).StatusCode);
    }

    private static async Task<HttpStatusCode> LogIn(HttpClient client, string password) =>
        (await client.PostAsJsonAsync("/api/auth/login", new { email = "ada@example.com", password })).StatusCode;
}
