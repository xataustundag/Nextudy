using Nextudy.Models;

namespace Nextudy.Infrastructure;

public static class Display
{
    public static (string Label, string Css) Status(SessionDisplayStatus s) => s switch
    {
        SessionDisplayStatus.Open => ("Open", "open"),
        SessionDisplayStatus.Full => ("Full", "full"),
        SessionDisplayStatus.InProgress => ("In progress", "inprogress"),
        SessionDisplayStatus.Completed => ("Completed", "completed"),
        SessionDisplayStatus.Cancelled => ("Cancelled", "cancelled"),
        _ => (s.ToString(), "")
    };

    public static (string Label, string Css) Status(AcademicTaskStatus s) => s switch
    {
        AcademicTaskStatus.Completed => ("Completed", "completed-task"),
        AcademicTaskStatus.Overdue => ("Overdue", "overdue"),
        _ => ("Pending", "pending")
    };

    public static string Kind(CalendarEventType t) => t.ToString().ToLowerInvariant();

    public static string NotificationKind(NotificationType t) => t switch
    {
        NotificationType.ExamReminder => "exam",
        NotificationType.AssignmentReminder => "assignment",
        NotificationType.TaskDueSoon => "task",
        NotificationType.TaskOverdue => "exam",
        NotificationType.SessionCancelled => "other",
        NotificationType.EventReminder => "personal",
        _ => "session"
    };

    public static string NotificationIcon(NotificationType t) => t switch
    {
        NotificationType.ExamReminder => "exam",
        NotificationType.AssignmentReminder => "book",
        NotificationType.TaskDueSoon => "task",
        NotificationType.TaskOverdue => "alert",
        NotificationType.SessionJoined => "users",
        NotificationType.SessionCancelled => "x",
        NotificationType.EventReminder => "calendar",
        _ => "clock"
    };

    public static string TimeRange(DateTime startUtc, DateTime endUtc)
    {
        var s = LocalTime.ToLocal(startUtc);
        var e = LocalTime.ToLocal(endUtc);
        return s.Date == e.Date ? $"{s:h:mm tt} – {e:h:mm tt}" : $"{s:MMM d, h:mm tt} – {e:MMM d, h:mm tt}";
    }

    public static string Duration(DateTime startUtc, DateTime endUtc)
    {
        var d = endUtc - startUtc;
        return d.TotalMinutes < 60 ? $"{(int)d.TotalMinutes} min"
            : d.Minutes == 0 ? $"{(int)d.TotalHours} h" : $"{(int)d.TotalHours} h {d.Minutes} min";
    }
}
