using Starter.Api.Data;

namespace Starter.Api.Features.Overview;

public static class SampleData
{
    // The number after a task says how many days ago it was finished.
    private static readonly (string Name, string Note, ProjectStatus Status, int? DueInDays, int Age, (string Title, int? DoneDaysAgo)[] Tasks)[] Projects =
    [
        ("Move to the new office", "Keys on the 1st. The old lease ends two weeks later.", ProjectStatus.Active, 9, 40,
            [("Sign the lease", 36), ("Order desks", 29), ("Book the movers", 12), ("Tell customers the new address", 5), ("Test the internet line", null), ("Hand back the old keys", null)]),
        ("Spring catalogue", "48 pages, printed and as a PDF.", ProjectStatus.Active, 23, 34,
            [("Choose the products", 27), ("Take the photos", 20), ("Write the texts", 6), ("Check the prices", 2), ("Send to the printer", null)]),
        ("New booking page", "Fewer questions, works on a phone.", ProjectStatus.Active, -2, 48,
            [("Watch five people book", 44), ("Draw the new steps", 33), ("Build it", 9), ("Try it with real bookings", 1), ("Switch over", null)]),
        ("Hire a second designer", "Start in autumn.", ProjectStatus.Planned, 55, 8,
            [("Write the job ad", 3), ("Agree on the salary", null), ("Post the ad", null)]),
        ("Customer survey", "Ten questions at most.", ProjectStatus.Planned, null, 6,
            [("Collect questions", null), ("Pick a tool", null)]),
        ("Winter newsletter", "Went to 1,200 readers.", ProjectStatus.Done, -20, 52,
            [("Write three stories", 41), ("Choose the pictures", 26), ("Send it", 19)]),
    ];

    public static void Add(AppDbContext db, User lead, DateTime now)
    {
        foreach (var sample in Projects)
        {
            var created = now.AddDays(-sample.Age);
            db.Projects.Add(new Project
            {
                TeamId = lead.TeamId,
                LeadId = lead.Id,
                Name = sample.Name,
                Note = sample.Note,
                Status = sample.Status,
                DueOn = sample.DueInDays is { } days ? DateOnly.FromDateTime(now).AddDays(days) : null,
                CreatedAt = created,
                Tasks = sample.Tasks
                    .Select((t, i) => new ProjectTask
                    {
                        Title = t.Title,
                        CreatedAt = created.AddMinutes(i),
                        DoneAt = t.DoneDaysAgo is { } ago ? now.AddDays(-ago) : null,
                    })
                    .ToList(),
            });
            db.Log(lead.TeamId, lead.Name, ActivityKind.ProjectCreated, sample.Name, created);
            foreach (var (title, doneDaysAgo) in sample.Tasks)
            {
                if (doneDaysAgo is { } ago)
                {
                    db.Log(lead.TeamId, lead.Name, ActivityKind.TaskFinished, title, now.AddDays(-ago));
                }
            }
        }
    }
}
