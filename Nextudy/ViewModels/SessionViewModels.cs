using System.ComponentModel.DataAnnotations;
using Nextudy.Infrastructure;
using Nextudy.Models;
using Nextudy.Services;

namespace Nextudy.ViewModels;

public class StudySessionFormViewModel : IValidatableObject
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Give the session a title.")]
    [StringLength(120, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 120 characters.")]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000)]
    [Display(Name = "Description (what will you cover?)")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Choose a subject.")]
    [StringLength(100)]
    public string Subject { get; set; } = string.Empty;

    [StringLength(20)]
    [Display(Name = "Course code (optional)")]
    public string? CourseCode { get; set; }

    [Required(ErrorMessage = "Enter a location.")]
    [StringLength(150)]
    public string Location { get; set; } = string.Empty;

    [Required(ErrorMessage = "Choose a start date and time.")]
    [Display(Name = "Starts")]
    [DataType(DataType.DateTime)]
    public DateTime? StartTime { get; set; }

    [Required(ErrorMessage = "Choose an end date and time.")]
    [Display(Name = "Ends")]
    [DataType(DataType.DateTime)]
    [DateAfter(nameof(StartTime))]
    public DateTime? EndTime { get; set; }

    [Required(ErrorMessage = "Enter the maximum number of students.")]
    [Range(StudySessionService.MinCapacity, StudySessionService.MaxCapacity, ErrorMessage = "Capacity must be between 2 and 50 students (including you).")]
    [Display(Name = "Maximum students (including you)")]
    public int? MaxParticipants { get; set; } = 6;

    public int CurrentParticipants { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartTime is { } start && EndTime is { } end)
        {
            if (end > start && end - start > TimeSpan.FromHours(12))
                yield return new ValidationResult("A study session can last at most 12 hours.", [nameof(EndTime)]);
            if (start.Year < 2000 || start.Year > 2100)
                yield return new ValidationResult("Enter a realistic date.", [nameof(StartTime)]);
        }
    }
}

public class SessionCardViewModel
{
    public required StudySession Session { get; init; }
    public required string OrganizerName { get; init; }
    public int ParticipantCount { get; init; }
    public SessionDisplayStatus Status { get; init; }
    public bool IsOrganizer { get; init; }
    public bool IsJoined { get; init; }
    public bool CanJoin { get; init; }
    /// <summary>A participant (not the organizer) may withdraw until the session ends, unless it was cancelled.</summary>
    public bool CanWithdraw => IsJoined && !IsOrganizer && Status is SessionDisplayStatus.Open or SessionDisplayStatus.Full or SessionDisplayStatus.InProgress;
    public int SpotsLeft => Math.Max(0, Session.MaxParticipants - ParticipantCount);
    public int FillPercent => Session.MaxParticipants == 0 ? 0 : Math.Min(100, ParticipantCount * 100 / Session.MaxParticipants);
}

public class SessionIndexViewModel
{
    public string? Search { get; set; }
    public string? Subject { get; set; }
    public DateTime? Date { get; set; }
    /// <summary>open | full | all</summary>
    public string Availability { get; set; } = "all";
    /// <summary>upcoming | past | all</summary>
    public string When { get; set; } = "upcoming";
    public IReadOnlyList<string> Subjects { get; set; } = [];
    public IReadOnlyList<SessionCardViewModel> Sessions { get; set; } = [];
    public bool HasFilters => !string.IsNullOrWhiteSpace(Search) || !string.IsNullOrWhiteSpace(Subject) || Date.HasValue || Availability != "all" || When != "upcoming";
}

public class SessionDetailsViewModel
{
    public required SessionCardViewModel Card { get; init; }
    public IReadOnlyList<ParticipantViewModel> Participants { get; init; } = [];
    public bool CanLeave { get; init; }
    public bool CanEdit { get; init; }
    public bool CanCancel { get; init; }
    public string? JoinBlockedReason { get; init; }
}

public record ParticipantViewModel(string FullName, string Initials, string? Major, bool IsOrganizer, DateTime JoinedAtUtc);

public class MySessionsViewModel
{
    public IReadOnlyList<SessionCardViewModel> Organized { get; init; } = [];
    public IReadOnlyList<SessionCardViewModel> Joined { get; init; } = [];
    public IReadOnlyList<SessionCardViewModel> Past { get; init; } = [];
}
