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
        Assert.Equal(HttpStatusCode.OK, await LogIn(client, TestApp.Password));

        for (var i = 0; i < 5; i++)
        {
            Assert.Equal(HttpStatusCode.Unauthorized, await LogIn(client, "wrong password"));
        }

        Assert.Equal(HttpStatusCode.Unauthorized, await LogIn(client, TestApp.Password));
    }

    private static async Task<HttpStatusCode> LogIn(HttpClient client, string password) =>
        (await client.PostAsJsonAsync("/api/auth/login", new { email = "ada@example.com", password })).StatusCode;
}
