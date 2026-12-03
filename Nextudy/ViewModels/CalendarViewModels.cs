using System.ComponentModel.DataAnnotations;
using Nextudy.Infrastructure;
using Nextudy.Models;

namespace Nextudy.ViewModels;

public class CalendarEventFormViewModel : IValidatableObject
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Enter a title.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Title must be between 2 and 150 characters.")]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Type")]
    public CalendarEventType EventType { get; set; } = CalendarEventType.Exam;

    [StringLength(100)]
    [Display(Name = "Course (optional)")]
    public string? Course { get; set; }

    [StringLength(150)]
    [Display(Name = "Location (optional)")]
    public string? Location { get; set; }

    [StringLength(2000)]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Choose a date and time.")]
    [Display(Name = "Starts / due")]
    [DataType(DataType.DateTime)]
    public DateTime? StartTime { get; set; }

    [Display(Name = "Ends (optional)")]
    [DataType(DataType.DateTime)]
    [DateAfter(nameof(StartTime))]
    public DateTime? EndTime { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartTime is { } s && (s.Year < 2000 || s.Year > 2100))
            yield return new ValidationResult("Enter a realistic date.", [nameof(StartTime)]);
    }
}

/// <summary>kind: session | exam | assignment | class | personal | other | task</summary>
public record CalendarItem(string Title, string Kind, string KindLabel, DateTime StartUtc, string Url, bool IsDone = false, string? Detail = null);

public class CalendarDay
{
    public DateTime Date { get; init; }
    public bool InMonth { get; init; }
    public bool IsToday { get; init; }
    public List<CalendarItem> Items { get; } = [];
}

public class CalendarMonthViewModel
{
    public int Year { get; init; }
    public int Month { get; init; }
    public string MonthName => new DateTime(Year, Month, 1).ToString("MMMM yyyy");
    public DateTime Previous => new DateTime(Year, Month, 1).AddMonths(-1);
    public DateTime Next => new DateTime(Year, Month, 1).AddMonths(1);
    public IReadOnlyList<CalendarDay> Days { get; init; } = [];
    public IReadOnlyList<CalendarItem> MonthItems { get; init; } = [];
}
