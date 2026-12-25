using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Starter.Api.Email;

namespace Starter.Api.Tests;

/// <summary>The real API on its own throwaway SQLite file.</summary>
public sealed class TestApp : WebApplicationFactory<Program>
{
    public const string Password = "correct horse battery";

    private readonly string _folder = Directory.CreateTempSubdirectory("starter-tests-").FullName;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:Default", $"Data Source={Path.Combine(_folder, "test.db")}");
        builder.UseSetting("Auth:KeysPath", Path.Combine(_folder, "keys"));
        builder.UseSetting("Auth:SecureCookies", "false");
        builder.ConfigureServices(services =>
        {
            // Nothing takes messages out of the mailbox, so a test can read them.
            services.Remove(services.Single(s => s.ImplementationType == typeof(MailSender)));
        });
    }

    /// <summary>A client that is signed in as the owner of a new team.</summary>
    public async Task<HttpClient> SignedInClient(string email, string name = "Test")
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/register", new { name, email, password = Password });
        response.EnsureSuccessStatusCode();
        return client;
    }

    /// <summary>A client that is signed in as someone the owner has invited.</summary>
    public async Task<HttpClient> InvitedClient(HttpClient owner, string email, string role = "member")
    {
        var client = CreateClient();
        var secret = await Invite(owner, email, role);
        var response = await client.PostAsJsonAsync("/api/auth/join", new { secret, name = email.Split('@')[0], password = Password });
        response.EnsureSuccessStatusCode();
        return client;
    }

    /// <summary>Invites someone and returns the secret at the end of the link.</summary>
    public static async Task<string> Invite(HttpClient owner, string email, string role = "member")
    {
        var response = await owner.PostAsJsonAsync("/api/team/invites", new { email, role });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("link").GetString()!.Split('/')[^1];
    }

    /// <summary>The next email the API wanted to send. Fails when there is none.</summary>
    public async Task<Message> NextEmail()
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(2));
        await foreach (var message in Services.GetRequiredService<Mailbox>().ReadAll(timeout.Token))
        {
            return message;
        }

        throw new InvalidOperationException("The mailbox is closed.");
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing && Directory.Exists(_folder))
        {
            SqliteConnection.ClearAllPools();
            Directory.Delete(_folder, recursive: true);
        }
    }
}
