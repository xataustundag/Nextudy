using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Nextudy.Models;

namespace Nextudy.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<StudySession> StudySessions => Set<StudySession>();
    public DbSet<SessionParticipant> SessionParticipants => Set<SessionParticipant>();
    public DbSet<AcademicTask> AcademicTasks => Set<AcademicTask>();
    public DbSet<CalendarEvent> CalendarEvents => Set<CalendarEvent>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<AppMetadata> AppMetadata => Set<AppMetadata>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<StudySession>(e =>
        {
            e.HasOne(s => s.Organizer)
                .WithMany(u => u.OrganizedSessions)
                .HasForeignKey(s => s.OrganizerId)
                .OnDelete(DeleteBehavior.Cascade);
            e.Property(s => s.Status).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(s => s.StartTimeUtc);
            e.HasIndex(s => s.Subject);
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_StudySessions_EndAfterStart", "\"EndTimeUtc\" > \"StartTimeUtc\"");
                t.HasCheckConstraint("CK_StudySessions_MaxParticipants", "\"MaxParticipants\" BETWEEN 2 AND 50");
            });
        });

        builder.Entity<SessionParticipant>(e =>
        {
            // Composite key = database-level guarantee that a student joins a session at most once.
            e.HasKey(p => new { p.StudySessionId, p.UserId });
            e.HasOne(p => p.StudySession)
                .WithMany(s => s.Participants)
                .HasForeignKey(p => p.StudySessionId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(p => p.User)
                .WithMany(u => u.SessionParticipations)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(p => p.UserId);
        });

        builder.Entity<AcademicTask>(e =>
        {
            e.HasOne(t => t.User).WithMany(u => u.Tasks).HasForeignKey(t => t.UserId).OnDelete(DeleteBehavior.Cascade);
            e.Property(t => t.Priority).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(t => new { t.UserId, t.DueDateUtc });
        });

        builder.Entity<CalendarEvent>(e =>
        {
            e.HasOne(c => c.User).WithMany(u => u.CalendarEvents).HasForeignKey(c => c.UserId).OnDelete(DeleteBehavior.Cascade);
            e.Property(c => c.EventType).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(c => new { c.UserId, c.StartTimeUtc });
        });

        builder.Entity<Notification>(e =>
        {
            e.HasOne(n => n.User).WithMany(u => u.Notifications).HasForeignKey(n => n.UserId).OnDelete(DeleteBehavior.Cascade);
            e.Property(n => n.Type).HasConversion<string>().HasMaxLength(30);
            e.HasIndex(n => new { n.UserId, n.DedupKey }).IsUnique();
            e.HasIndex(n => new { n.UserId, n.IsRead });
        });
    }
}
