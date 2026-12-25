using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Starter.Api.Tests;

public sealed class TeamTests : IDisposable
{
    private readonly TestApp _app = new();

    public void Dispose() => _app.Dispose();

    [Fact]
    public async Task An_invited_person_joins_the_team_with_the_invited_email()
    {
        var ada = await _app.SignedInClient("ada@example.com", "Ada");
        var secret = await TestApp.Invite(ada, "Bob@example.com");
        var client = _app.CreateClient();

        var invite = await client.GetFromJsonAsync<JsonElement>($"/api/auth/invites/{secret}");
        var join = await client.PostAsJsonAsync("/api/auth/join", new { secret, name = "Bob", password = TestApp.Password });
        var again = await _app.CreateClient().PostAsJsonAsync("/api/auth/join", new { secret, name = "Eve", password = TestApp.Password });

        Assert.Equal("Ada’s team", invite.GetProperty("team").GetString());
        Assert.Equal(HttpStatusCode.NoContent, join.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, again.StatusCode);
        var me = await client.GetFromJsonAsync<JsonElement>("/api/auth/me");
        Assert.Equal("bob@example.com", me.GetProperty("email").GetString());
        Assert.Equal("member", me.GetProperty("role").GetString());
        Assert.Equal("Ada’s team", me.GetProperty("team").GetString());
    }

    [Fact]
    public async Task Inviting_again_replaces_the_first_link()
    {
        var ada = await _app.SignedInClient("ada@example.com");
        var first = await TestApp.Invite(ada, "bob@example.com");
        var second = await TestApp.Invite(ada, "bob@example.com");

        var client = _app.CreateClient();

        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"/api/auth/invites/{first}")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync($"/api/auth/invites/{second}")).StatusCode);
    }

    [Fact]
    public async Task Members_can_look_but_not_manage()
    {
        var ada = await _app.SignedInClient("ada@example.com");
        var bob = await _app.InvitedClient(ada, "bob@example.com");
        await TestApp.Invite(ada, "cleo@example.com");
        var adasId = await IdOf(ada);

        HttpResponseMessage[] answers =
        [
            await bob.PutAsJsonAsync("/api/team", new { name = "Bob’s team" }),
            await bob.PostAsJsonAsync("/api/team/invites", new { email = "eve@example.com", role = "owner" }),
            await bob.PutAsJsonAsync($"/api/team/members/{await IdOf(bob)}", new { role = "owner" }),
            await bob.DeleteAsync($"/api/team/members/{adasId}"),
        ];
        var team = await Team(bob);

        Assert.All(answers, a => Assert.Equal(HttpStatusCode.Forbidden, a.StatusCode));
        Assert.Equal(2, team.GetProperty("members").GetArrayLength());
        Assert.Equal(0, team.GetProperty("invites").GetArrayLength());
    }

    [Fact]
    public async Task A_team_always_keeps_an_owner()
    {
        var ada = await _app.SignedInClient("ada@example.com");
        var bob = await _app.InvitedClient(ada, "bob@example.com");
        var adasId = await IdOf(ada);

        Assert.Equal(HttpStatusCode.Conflict, (await ada.PutAsJsonAsync($"/api/team/members/{adasId}", new { role = "member" })).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await ada.DeleteAsync($"/api/team/members/{adasId}")).StatusCode);

        Assert.Equal(HttpStatusCode.NoContent, (await ada.PutAsJsonAsync($"/api/team/members/{await IdOf(bob)}", new { role = "owner" })).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await ada.PutAsJsonAsync($"/api/team/members/{adasId}", new { role = "member" })).StatusCode);
    }

    [Fact]
    public async Task A_removed_member_is_signed_out_and_their_projects_stay()
    {
        var ada = await _app.SignedInClient("ada@example.com");
        var bob = await _app.InvitedClient(ada, "bob@example.com");
        var bobsId = await IdOf(bob);
        await bob.PostAsJsonAsync("/api/projects", new { name = "Bob’s project", status = "active", leadId = bobsId });

        var response = await ada.DeleteAsync($"/api/team/members/{bobsId}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await bob.GetAsync("/api/projects")).StatusCode);
        var project = (await ada.GetFromJsonAsync<JsonElement>("/api/projects")).GetProperty("items")[0];
        Assert.Equal(JsonValueKind.Null, project.GetProperty("lead").ValueKind);
    }

    [Fact]
    public async Task Owners_cannot_touch_another_team()
    {
        var ada = await _app.SignedInClient("ada@example.com");
        var eve = await _app.SignedInClient("eve@example.com");
        var adasId = await IdOf(ada);

        Assert.Equal(HttpStatusCode.NotFound, (await eve.PutAsJsonAsync($"/api/team/members/{adasId}", new { role = "member" })).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await eve.DeleteAsync($"/api/team/members/{adasId}")).StatusCode);
    }

    [Fact]
    public async Task The_history_belongs_to_one_team()
    {
        var ada = await _app.SignedInClient("ada@example.com", "Ada");
        var eve = await _app.SignedInClient("eve@example.com", "Eve");
        await ada.PostAsJsonAsync("/api/projects", new { name = "Website", status = "planned" });

        var adas = (await ada.GetFromJsonAsync<JsonElement>("/api/activity")).GetProperty("items");
        var eves = (await eve.GetFromJsonAsync<JsonElement>("/api/activity")).GetProperty("items");

        Assert.Equal(["projectCreated", "teamCreated"], adas.EnumerateArray().Select(a => a.GetProperty("kind").GetString()));
        Assert.Equal(1, eves.GetArrayLength());
    }

    [Fact]
    public async Task Samples_fill_an_empty_team_once()
    {
        var ada = await _app.SignedInClient("ada@example.com");

        var first = await ada.PostAsync("/api/overview/samples", null);
        var second = await ada.PostAsync("/api/overview/samples", null);
        var overview = await ada.GetFromJsonAsync<JsonElement>("/api/overview");

        Assert.Equal(HttpStatusCode.NoContent, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
        Assert.Equal(3, overview.GetProperty("active").GetInt32());
        Assert.Equal(1, overview.GetProperty("overdue").GetInt32());
        Assert.Equal(8, overview.GetProperty("weeks").GetArrayLength());
        Assert.Equal(16, overview.GetProperty("weeks").EnumerateArray().Sum(w => w.GetProperty("finished").GetInt32()));
    }

    private static async Task<string> IdOf(HttpClient client) =>
        (await client.GetFromJsonAsync<JsonElement>("/api/auth/me")).GetProperty("id").GetString()!;

    private static Task<JsonElement> Team(HttpClient client) => client.GetFromJsonAsync<JsonElement>("/api/team");
}
