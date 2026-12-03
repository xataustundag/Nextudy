using Nextudy.Models;

namespace Nextudy.ViewModels;

public class DashboardViewModel
{
    public required ApplicationUser User { get; init; }
    public IReadOnlyList<SessionCardViewModel> UpcomingSessions { get; init; } = [];
    public IReadOnlyList<SessionCardViewModel> SuggestedSessions { get; init; } = [];
    public IReadOnlyList<CalendarEvent> UpcomingExams { get; init; } = [];
    public IReadOnlyList<CalendarEvent> UpcomingAssignments { get; init; } = [];
    public IReadOnlyList<TaskItemViewModel> PendingTasks { get; init; } = [];
    public IReadOnlyList<AcademicTask> RecentlyCompletedTasks { get; init; } = [];
    public IReadOnlyList<Notification> Reminders { get; init; } = [];

    public int UpcomingSessionCount { get; init; }
    public int PendingTaskCount { get; init; }
    public int OverdueTaskCount { get; init; }
    public int CompletedTaskCount { get; init; }
    public int UpcomingExamCount { get; init; }
    public int UpcomingAssignmentCount { get; init; }
    public int UnreadNotificationCount { get; init; }
    public int SessionsOrganizedCount { get; init; }
    public int SessionsAttendedCount { get; init; }
    public int TasksCompletedThisWeek { get; init; }
    public int TaskCompletionPercent => PendingTaskCount + OverdueTaskCount + CompletedTaskCount == 0 ? 0
        : CompletedTaskCount * 100 / (PendingTaskCount + OverdueTaskCount + CompletedTaskCount);
}
