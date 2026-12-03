using System.ComponentModel.DataAnnotations;
using Nextudy.Models;

namespace Nextudy.ViewModels;

public class TaskFormViewModel : IValidatableObject
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Enter a task title.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Title must be between 2 and 150 characters.")]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    [StringLength(100)]
    [Display(Name = "Course (optional)")]
    public string? Course { get; set; }

    [Required(ErrorMessage = "Choose a deadline.")]
    [Display(Name = "Deadline")]
    [DataType(DataType.DateTime)]
    public DateTime? DueDate { get; set; }

    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    public bool IsCompleted { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DueDate is { } d && (d.Year < 2000 || d.Year > 2100))
            yield return new ValidationResult("Enter a realistic deadline.", [nameof(DueDate)]);
    }
}

public record TaskItemViewModel(AcademicTask Task, AcademicTaskStatus Status);

public class TaskIndexViewModel
{
    /// <summary>all | pending | overdue | completed</summary>
    public string Filter { get; set; } = "all";
    public IReadOnlyList<TaskItemViewModel> Tasks { get; set; } = [];
    public int PendingCount { get; set; }
    public int OverdueCount { get; set; }
    public int CompletedCount { get; set; }
    public int TotalCount => PendingCount + OverdueCount + CompletedCount;
}
