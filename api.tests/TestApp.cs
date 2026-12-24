using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;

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
    }

    /// <summary>A client that is signed in as a new user.</summary>
    public async Task<HttpClient> SignedInClient(string email)
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/register", new { name = "Test", email, password = Password });
        response.EnsureSuccessStatusCode();
        return client;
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
