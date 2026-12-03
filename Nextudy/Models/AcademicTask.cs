using System.ComponentModel.DataAnnotations;

namespace Nextudy.Models;

public enum TaskPriority
{
    Low = 0,
    Medium = 1,
    High = 2
}

/// <summary>Display status. Only completion is stored; "Overdue" is derived from the deadline.</summary>
public enum AcademicTaskStatus
{
    Pending,
    Completed,
    Overdue
}

/// <summary>A private to-do item with a deadline, owned by exactly one student.</summary>
public class AcademicTask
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

    /// <summary>Deadline in UTC.</summary>
    public DateTime DueDateUtc { get; set; }

    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    public bool IsCompleted { get; set; }
    public DateTime? CompletedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAtUtc { get; set; }

    public AcademicTaskStatus GetStatus(DateTime nowUtc) =>
        IsCompleted ? AcademicTaskStatus.Completed
        : DueDateUtc < nowUtc ? AcademicTaskStatus.Overdue
        : AcademicTaskStatus.Pending;
}
