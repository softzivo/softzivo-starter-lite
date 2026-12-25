using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Starter.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Team> Teams => Set<Team>();

    public DbSet<User> Users => Set<User>();

    public DbSet<Invite> Invites => Set<Invite>();

    public DbSet<Project> Projects => Set<Project>();

    public DbSet<ProjectTask> Tasks => Set<ProjectTask>();

    public DbSet<Activity> Activities => Set<Activity>();

    /// <summary>Adds a line to the team's history. It is saved together with the change it describes.</summary>
    public void Log(Guid teamId, string actor, ActivityKind kind, string subject, DateTime at) =>
        Activities.Add(new Activity { TeamId = teamId, Actor = actor, Kind = kind, Subject = subject, At = at });

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Team>().Property(t => t.Name).HasMaxLength(100);

        model.Entity<User>(user =>
        {
            user.Property(u => u.Name).HasMaxLength(100);
            user.Property(u => u.Email).HasMaxLength(254);
            user.HasIndex(u => u.Email).IsUnique();
            user.HasIndex(u => u.ResetHash);
            user.HasOne<Team>().WithMany().HasForeignKey(u => u.TeamId).OnDelete(DeleteBehavior.Cascade);
        });

        model.Entity<Invite>(invite =>
        {
            invite.Property(i => i.Email).HasMaxLength(254);
            invite.HasIndex(i => i.SecretHash).IsUnique();
            invite.HasIndex(i => new { i.TeamId, i.Email }).IsUnique();
            invite.HasOne<Team>().WithMany().HasForeignKey(i => i.TeamId).OnDelete(DeleteBehavior.Cascade);
        });

        model.Entity<Project>(project =>
        {
            project.Property(p => p.Name).HasMaxLength(120);
            project.Property(p => p.Note).HasMaxLength(1000);
            project.HasIndex(p => new { p.TeamId, p.CreatedAt });
            project.HasOne<Team>().WithMany().HasForeignKey(p => p.TeamId).OnDelete(DeleteBehavior.Cascade);
            project.HasOne(p => p.Lead).WithMany().HasForeignKey(p => p.LeadId).OnDelete(DeleteBehavior.SetNull);
            project.HasMany(p => p.Tasks).WithOne().HasForeignKey(t => t.ProjectId).OnDelete(DeleteBehavior.Cascade);
        });

        model.Entity<ProjectTask>().Property(t => t.Title).HasMaxLength(200);

        model.Entity<Activity>(activity =>
        {
            activity.Property(a => a.Actor).HasMaxLength(100);
            activity.Property(a => a.Subject).HasMaxLength(254);
            activity.HasIndex(a => new { a.TeamId, a.At });
            activity.HasOne<Team>().WithMany().HasForeignKey(a => a.TeamId).OnDelete(DeleteBehavior.Cascade);
        });
    }

    // SQLite forgets that a time is UTC. Without this, the JSON would have no
    // "Z" and browsers would read the time as local.
    protected override void ConfigureConventions(ModelConfigurationBuilder conventions) =>
        conventions.Properties<DateTime>().HaveConversion<UtcConverter>();

    private sealed class UtcConverter() : ValueConverter<DateTime, DateTime>(
        value => value.ToUniversalTime(),
        value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
}
