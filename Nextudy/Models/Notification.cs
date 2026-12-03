using System.ComponentModel.DataAnnotations;

namespace Nextudy.Models;

public enum NotificationType
{
    SessionReminder = 0,
    ExamReminder = 1,
    AssignmentReminder = 2,
    TaskDueSoon = 3,
    TaskOverdue = 4,
    SessionJoined = 5,
    SessionCancelled = 6,
    EventReminder = 7
}

/// <summary>
/// An in-app notification. Nextudy never sends e-mail, SMS or push messages: every reminder is shown inside the app only.
/// </summary>
public class Notification
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public NotificationType Type { get; set; }

    [Required, StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(500)]
    public string Message { get; set; } = string.Empty;

    /// <summary>Relative in-app URL the notification points to.</summary>
    [StringLength(300)]
    public string? Link { get; set; }

    /// <summary>Stable de-duplication key, unique per user (e.g. "session-reminder:12:638...").</summary>
    [Required, StringLength(200)]
    public string DedupKey { get; set; } = string.Empty;

    public bool IsRead { get; set; }
    public DateTime? ReadAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
