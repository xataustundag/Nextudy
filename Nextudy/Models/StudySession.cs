using System.ComponentModel.DataAnnotations;

namespace Nextudy.Models;

/// <summary>Stored lifecycle state. "Completed", "Full" and "In progress" are derived from times and participant counts.</summary>
public enum SessionStatus
{
    Scheduled = 0,
    Cancelled = 1
}

/// <summary>What a student sees for a session right now (computed, never stored).</summary>
public enum SessionDisplayStatus
{
    Open,
    Full,
    InProgress,
    Completed,
    Cancelled
}

public class StudySession
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    [Required, StringLength(100)]
    public string Subject { get; set; } = string.Empty;

    [StringLength(20)]
    public string? CourseCode { get; set; }

    [Required, StringLength(150)]
    public string Location { get; set; } = string.Empty;

    /// <summary>Start time stored in UTC.</summary>
    public DateTime StartTimeUtc { get; set; }

    /// <summary>End time stored in UTC.</summary>
    public DateTime EndTimeUtc { get; set; }

    /// <summary>Maximum number of students including the organizer.</summary>
    public int MaxParticipants { get; set; }

    public SessionStatus Status { get; set; } = SessionStatus.Scheduled;

    [Required]
    public string OrganizerId { get; set; } = string.Empty;
    public ApplicationUser? Organizer { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAtUtc { get; set; }

    public ICollection<SessionParticipant> Participants { get; set; } = new List<SessionParticipant>();
}
