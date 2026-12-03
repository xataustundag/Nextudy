using System.ComponentModel.DataAnnotations;

namespace Nextudy.Models;

/// <summary>Kinds of personal academic events. Exams and assignment deadlines are calendar events with these types.</summary>
public enum CalendarEventType
{
    Exam = 0,
    Assignment = 1,
    Class = 2,
    Personal = 3,
    Other = 4
}

/// <summary>A private academic event (exam, assignment deadline, class, personal event) owned by one student.</summary>
public class CalendarEvent
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    [Required, StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    [StringLength(100)]
    public string? Course { get; set; }

    [StringLength(150)]
    public string? Location { get; set; }

    public CalendarEventType EventType { get; set; } = CalendarEventType.Personal;

    /// <summary>Start (or due time for assignments) in UTC.</summary>
    public DateTime StartTimeUtc { get; set; }

    public DateTime? EndTimeUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAtUtc { get; set; }
}
