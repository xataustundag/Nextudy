using Microsoft.EntityFrameworkCore;
using Nextudy.Data;
using Nextudy.Infrastructure;
using Nextudy.Models;

namespace Nextudy.Services;

/// <summary>
/// Generates in-app reminders from the student's real records. Nothing is sent by e-mail, SMS or push.
/// Each reminder has a stable de-duplication key, so syncing repeatedly never creates duplicates.
/// </summary>
public class NotificationService(ApplicationDbContext db, TimeProvider clock, ILogger<NotificationService> logger)
{
    public static readonly TimeSpan SessionWindow = TimeSpan.FromHours(24);
    public static readonly TimeSpan ExamWindow = TimeSpan.FromDays(3);
    public static readonly TimeSpan AssignmentWindow = TimeSpan.FromDays(3);
    public static readonly TimeSpan EventWindow = TimeSpan.FromHours(24);
    public static readonly TimeSpan TaskWindow = TimeSpan.FromHours(24);

    public async Task SyncRemindersAsync(string userId, CancellationToken ct = default)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var candidates = new List<Notification>();

        var sessions = await db.SessionParticipants.AsNoTracking()
            .Where(p => p.UserId == userId
                        && p.StudySession!.Status == SessionStatus.Scheduled
                        && p.StudySession.StartTimeUtc > now
                        && p.StudySession.StartTimeUtc <= now + SessionWindow)
            .Select(p => p.StudySession!)
            .ToListAsync(ct);
        candidates.AddRange(sessions.Select(s => New(userId, NotificationType.SessionReminder, "Upcoming study session",
            $"\"{s.Title}\" starts {LocalTime.Friendly(s.StartTimeUtc, now)} at {s.Location}.",
            $"/StudySessions/Details/{s.Id}", $"session-reminder:{s.Id}:{s.StartTimeUtc.Ticks}")));

        var maxWindow = new[] { ExamWindow, AssignmentWindow, EventWindow }.Max();
        var events = await db.CalendarEvents.AsNoTracking()
            .Where(e => e.UserId == userId && e.StartTimeUtc > now && e.StartTimeUtc <= now + maxWindow)
            .ToListAsync(ct);
        foreach (var e in events)
        {
            var (type, window, title, verb) = e.EventType switch
            {
                CalendarEventType.Exam => (NotificationType.ExamReminder, ExamWindow, "Upcoming exam", "is"),
                CalendarEventType.Assignment => (NotificationType.AssignmentReminder, AssignmentWindow, "Assignment due soon", "is due"),
                _ => (NotificationType.EventReminder, EventWindow, "Upcoming event", "starts")
            };
            if (e.StartTimeUtc > now + window) continue;
            candidates.Add(New(userId, type, title, $"{e.Title}{(e.Course is null ? "" : $" ({e.Course})")} {verb} {LocalTime.Friendly(e.StartTimeUtc, now)}.",
                $"/Calendar/Event/{e.Id}", $"event-reminder:{e.Id}:{e.StartTimeUtc.Ticks}"));
        }

        var tasks = await db.AcademicTasks.AsNoTracking()
            .Where(t => t.UserId == userId && !t.IsCompleted && t.DueDateUtc <= now + TaskWindow)
            .ToListAsync(ct);
        foreach (var t in tasks)
        {
            candidates.Add(t.DueDateUtc < now
                ? New(userId, NotificationType.TaskOverdue, "Task overdue",
                    $"\"{t.Title}\" was due {LocalTime.Friendly(t.DueDateUtc, now)}.", $"/Tasks/Edit/{t.Id}", $"task-overdue:{t.Id}:{t.DueDateUtc.Ticks}")
                : New(userId, NotificationType.TaskDueSoon, "Task due soon",
                    $"\"{t.Title}\" is due {LocalTime.Friendly(t.DueDateUtc, now)}.", $"/Tasks/Edit/{t.Id}", $"task-due:{t.Id}:{t.DueDateUtc.Ticks}"));
        }

        if (candidates.Count == 0) return;

        var keys = candidates.Select(c => c.DedupKey).ToList();
        var existing = await db.Notifications.AsNoTracking()
            .Where(n => n.UserId == userId && keys.Contains(n.DedupKey))
            .Select(n => n.DedupKey).ToListAsync(ct);
        var fresh = candidates.Where(c => !existing.Contains(c.DedupKey)).DistinctBy(c => c.DedupKey).ToList();
        if (fresh.Count == 0) return;

        db.Notifications.AddRange(fresh);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex)
        {
            // Another request created the same reminders concurrently; the unique index kept the data consistent.
            logger.LogDebug(ex, "Concurrent reminder sync for {UserId}", userId);
            foreach (var n in fresh) db.Entry(n).State = EntityState.Detached;
        }
    }

    public async Task CreateIfMissingAsync(string userId, NotificationType type, string title, string message, string? link, string dedupKey, CancellationToken ct = default)
    {
        if (await db.Notifications.AnyAsync(n => n.UserId == userId && n.DedupKey == dedupKey, ct)) return;
        var n = New(userId, type, title, message, link, dedupKey);
        db.Notifications.Add(n);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            db.Entry(n).State = EntityState.Detached;
        }
    }

    public Task<int> UnreadCountAsync(string userId, CancellationToken ct = default) =>
        db.Notifications.CountAsync(n => n.UserId == userId && !n.IsRead, ct);

    private Notification New(string userId, NotificationType type, string title, string message, string? link, string key) => new()
    {
        UserId = userId,
        Type = type,
        Title = title,
        Message = message.Length > 500 ? message[..497] + "..." : message,
        Link = link,
        DedupKey = key,
        CreatedAtUtc = clock.GetUtcNow().UtcDateTime
    };
}
