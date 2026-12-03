using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nextudy.Data;
using Nextudy.Infrastructure;
using Nextudy.Models;
using Nextudy.Services;
using Nextudy.ViewModels;

namespace Nextudy.Controllers;

/// <summary>Every number on the dashboard is calculated from the student's database records.</summary>
[Authorize]
public class DashboardController(ApplicationDbContext db, UserManager<ApplicationUser> users, NotificationService notifications, TimeProvider clock) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var user = await users.GetUserAsync(User);
        if (user is null) return Challenge();
        var userId = user.Id;

        await notifications.SyncRemindersAsync(userId, ct);

        var myUpcoming = db.StudySessions.Where(s => s.Status == SessionStatus.Scheduled && s.EndTimeUtc > now
                                                     && s.Participants.Any(p => p.UserId == userId));
        var upcomingSessions = await myUpcoming.OrderBy(s => s.StartTimeUtc).Take(5).ToCardsAsync(userId, now, ct);
        var suggested = await db.StudySessions
            .Where(s => s.Status == SessionStatus.Scheduled && s.StartTimeUtc > now
                        && s.Participants.Count < s.MaxParticipants
                        && !s.Participants.Any(p => p.UserId == userId))
            .OrderBy(s => s.StartTimeUtc).Take(3).ToCardsAsync(userId, now, ct);

        var horizon = now.AddDays(30);
        var events = db.CalendarEvents.AsNoTracking().Where(e => e.UserId == userId && e.StartTimeUtc >= now);
        var tasks = db.AcademicTasks.AsNoTracking().Where(t => t.UserId == userId);
        var weekStart = LocalTime.ToUtc(LocalTime.TodayLocal(now).AddDays(-6));

        var pendingTasks = await tasks.Where(t => !t.IsCompleted).OrderBy(t => t.DueDateUtc).Take(6).ToListAsync(ct);

        var model = new DashboardViewModel
        {
            User = user,
            UpcomingSessions = upcomingSessions,
            SuggestedSessions = suggested,
            UpcomingExams = await events.Where(e => e.EventType == CalendarEventType.Exam && e.StartTimeUtc <= horizon).OrderBy(e => e.StartTimeUtc).Take(4).ToListAsync(ct),
            UpcomingAssignments = await events.Where(e => e.EventType == CalendarEventType.Assignment && e.StartTimeUtc <= horizon).OrderBy(e => e.StartTimeUtc).Take(4).ToListAsync(ct),
            PendingTasks = pendingTasks.Select(t => new TaskItemViewModel(t, t.GetStatus(now))).ToList(),
            RecentlyCompletedTasks = await tasks.Where(t => t.IsCompleted).OrderByDescending(t => t.CompletedAtUtc).Take(3).ToListAsync(ct),
            Reminders = await db.Notifications.AsNoTracking().Where(n => n.UserId == userId && !n.IsRead).OrderByDescending(n => n.CreatedAtUtc).Take(5).ToListAsync(ct),

            UpcomingSessionCount = await myUpcoming.CountAsync(ct),
            PendingTaskCount = await tasks.CountAsync(t => !t.IsCompleted && t.DueDateUtc >= now, ct),
            OverdueTaskCount = await tasks.CountAsync(t => !t.IsCompleted && t.DueDateUtc < now, ct),
            CompletedTaskCount = await tasks.CountAsync(t => t.IsCompleted, ct),
            UpcomingExamCount = await events.CountAsync(e => e.EventType == CalendarEventType.Exam && e.StartTimeUtc <= horizon, ct),
            UpcomingAssignmentCount = await events.CountAsync(e => e.EventType == CalendarEventType.Assignment && e.StartTimeUtc <= horizon, ct),
            UnreadNotificationCount = await notifications.UnreadCountAsync(userId, ct),
            SessionsOrganizedCount = await db.StudySessions.CountAsync(s => s.OrganizerId == userId, ct),
            SessionsAttendedCount = await db.SessionParticipants.CountAsync(p => p.UserId == userId && p.StudySession!.Status == SessionStatus.Scheduled && p.StudySession.EndTimeUtc <= now, ct),
            TasksCompletedThisWeek = await tasks.CountAsync(t => t.IsCompleted && t.CompletedAtUtc >= weekStart, ct)
        };
        return View(model);
    }
}
