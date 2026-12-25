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

        var updated = await client.PutAsJsonAsync($"/api/projects/{id}", new { name = "New website", note = "Launch in May", status = "done", dueOn = "2026-05-01" });
        var project = (await List(client)).GetProperty("items")[0];

        Assert.Equal(HttpStatusCode.NoContent, updated.StatusCode);
        Assert.Equal("New website", project.GetProperty("name").GetString());
        Assert.Equal("done", project.GetProperty("status").GetString());
        Assert.Equal("2026-05-01", project.GetProperty("dueOn").GetString());
        Assert.EndsWith("Z", project.GetProperty("createdAt").GetString());

        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync($"/api/projects/{id}")).StatusCode);
        Assert.Equal(0, (await List(client)).GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task Another_teams_projects_are_out_of_reach()
    {
        var ada = await _app.SignedInClient("ada@example.com");
        var bob = await _app.SignedInClient("bob@example.com");
        var id = await Create(ada, "Private");
        var task = await AddTask(ada, id, "Secret task");

        HttpResponseMessage[] answers =
        [
            await bob.GetAsync($"/api/projects/{id}"),
            await bob.PutAsJsonAsync($"/api/projects/{id}", new { name = "Mine now", status = "done" }),
            await bob.DeleteAsync($"/api/projects/{id}"),
            await bob.PostAsJsonAsync($"/api/projects/{id}/tasks", new { title = "Mine too", done = false }),
            await bob.PutAsJsonAsync($"/api/projects/{id}/tasks/{task}", new { title = "Mine too", done = true }),
            await bob.DeleteAsync($"/api/projects/{id}/tasks/{task}"),
        ];

        Assert.All(answers, a => Assert.Equal(HttpStatusCode.NotFound, a.StatusCode));
        Assert.Equal(0, (await List(bob)).GetProperty("total").GetInt32());
        var project = (await List(ada)).GetProperty("items")[0];
        Assert.Equal("Private", project.GetProperty("name").GetString());
        Assert.Equal(1, project.GetProperty("tasks").GetInt32());
        Assert.Equal(0, project.GetProperty("tasksDone").GetInt32());
    }

    [Fact]
    public async Task A_team_shares_its_projects_but_only_owners_delete_them()
    {
        var ada = await _app.SignedInClient("ada@example.com");
        var bob = await _app.InvitedClient(ada, "bob@example.com");
        var id = await Create(ada, "Shared");

        var update = await bob.PutAsJsonAsync($"/api/projects/{id}", new { name = "Shared by two", status = "active" });
        var delete = await bob.DeleteAsync($"/api/projects/{id}");

        Assert.Equal(HttpStatusCode.NoContent, update.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, delete.StatusCode);
        Assert.Equal("Shared by two", (await List(ada)).GetProperty("items")[0].GetProperty("name").GetString());
    }

    [Fact]
    public async Task The_lead_must_be_in_the_team()
    {
        var ada = await _app.SignedInClient("ada@example.com");
        var bob = await _app.SignedInClient("bob@example.com");
        var bobsId = (await bob.GetFromJsonAsync<JsonElement>("/api/auth/me")).GetProperty("id").GetString();

        var response = await ada.PostAsJsonAsync("/api/projects", new { name = "Website", status = "planned", leadId = bobsId });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Finished_tasks_count_towards_the_project()
    {
        var client = await _app.SignedInClient("ada@example.com");
        var id = await Create(client, "Website");
        var first = await AddTask(client, id, "Draw it");
        await AddTask(client, id, "Build it");

        await client.PutAsJsonAsync($"/api/projects/{id}/tasks/{first}", new { title = "Draw it", done = true });

        var details = await client.GetFromJsonAsync<JsonElement>($"/api/projects/{id}");
        Assert.Equal(2, details.GetProperty("project").GetProperty("tasks").GetInt32());
        Assert.Equal(1, details.GetProperty("project").GetProperty("tasksDone").GetInt32());
        Assert.Equal(["Draw it", "Build it"], details.GetProperty("tasks").EnumerateArray().Select(t => t.GetProperty("title").GetString()));
    }

    [Fact]
    public async Task Projects_can_be_searched_and_filtered()
    {
        var client = await _app.SignedInClient("ada@example.com");
        await Create(client, "Website", "active");
        await Create(client, "Web shop", "done");
        await Create(client, "Newsletter", "active");

        var found = await client.GetFromJsonAsync<JsonElement>("/api/projects?search=WEB&status=active");

        Assert.Equal(1, found.GetProperty("total").GetInt32());
        Assert.Equal("Website", found.GetProperty("items")[0].GetProperty("name").GetString());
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
    [InlineData("/api/projects?page=two")]
    [InlineData("/api/projects?status=lost")]
    public async Task Bad_filters_are_refused(string url)
    {
        var client = await _app.SignedInClient("ada@example.com");

        Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync(url)).StatusCode);
    }

    [Fact]
    public async Task Projects_need_a_session()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await _app.CreateClient().GetAsync("/api/projects")).StatusCode);
    }

    private static async Task<string> Create(HttpClient client, string name, string status = "planned")
    {
        var response = await client.PostAsJsonAsync("/api/projects", new { name, status });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetString()!;
    }

    private static async Task<string> AddTask(HttpClient client, string project, string title)
    {
        var response = await client.PostAsJsonAsync($"/api/projects/{project}/tasks", new { title, done = false });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetString()!;
    }

    private static Task<JsonElement> List(HttpClient client, int page = 1) =>
        client.GetFromJsonAsync<JsonElement>($"/api/projects?page={page}");
}
