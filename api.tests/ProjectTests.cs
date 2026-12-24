using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Starter.Api.Tests;

public sealed class ProjectTests : IDisposable
{
    private readonly TestApp _app = new();

    public void Dispose() => _app.Dispose();

    [Fact]
    public async Task Projects_can_be_created_changed_and_deleted()
    {
        var client = await _app.SignedInClient("ada@example.com");
        var id = await Create(client, "Website");

        var updated = await client.PutAsJsonAsync($"/api/projects/{id}", new { name = "New website", note = "Launch in May", done = true });
        var project = (await List(client)).GetProperty("items")[0];

        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal("New website", project.GetProperty("name").GetString());
        Assert.True(project.GetProperty("done").GetBoolean());
        Assert.EndsWith("Z", project.GetProperty("createdAt").GetString());

        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync($"/api/projects/{id}")).StatusCode);
        Assert.Equal(0, (await List(client)).GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task Another_users_projects_are_out_of_reach()
    {
        var ada = await _app.SignedInClient("ada@example.com");
        var bob = await _app.SignedInClient("bob@example.com");
        var id = await Create(ada, "Private");

        var update = await bob.PutAsJsonAsync($"/api/projects/{id}", new { name = "Mine now", done = false });
        var delete = await bob.DeleteAsync($"/api/projects/{id}");

        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        Assert.Equal(0, (await List(bob)).GetProperty("total").GetInt32());
        Assert.Equal("Private", (await List(ada)).GetProperty("items")[0].GetProperty("name").GetString());
    }

    [Fact]
    public async Task Lists_come_in_pages_newest_first()
    {
        var client = await _app.SignedInClient("ada@example.com");
        for (var i = 1; i <= 12; i++)
        {
            await Create(client, $"Project {i}");
        }

        var first = await List(client);
        var second = await List(client, page: 2);

        Assert.Equal("Project 12", first.GetProperty("items")[0].GetProperty("name").GetString());
        Assert.Equal(2, first.GetProperty("pages").GetInt32());
        Assert.Equal(2, second.GetProperty("items").GetArrayLength());
    }

    [Theory]
    [InlineData("/api/projects?page=0")]
    [InlineData("/api/projects?page=-1")]
    public async Task Page_numbers_start_at_one(string url)
    {
        var client = await _app.SignedInClient("ada@example.com");

        Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync(url)).StatusCode);
    }

    [Fact]
    public async Task Projects_need_a_session()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await _app.CreateClient().GetAsync("/api/projects")).StatusCode);
    }

    private static async Task<string> Create(HttpClient client, string name)
    {
        var response = await client.PostAsJsonAsync("/api/projects", new { name, done = false });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetString()!;
    }

    private static Task<JsonElement> List(HttpClient client, int page = 1) =>
        client.GetFromJsonAsync<JsonElement>($"/api/projects?page={page}");
}
