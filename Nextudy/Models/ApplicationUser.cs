using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Nextudy.Models;

/// <summary>A Nextudy student account. Authentication data (password hash, lockout, etc.) comes from ASP.NET Core Identity.</summary>
public class ApplicationUser : IdentityUser
{
    [Required, StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Major { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<StudySession> OrganizedSessions { get; set; } = new List<StudySession>();
    public ICollection<SessionParticipant> SessionParticipations { get; set; } = new List<SessionParticipant>();
    public ICollection<AcademicTask> Tasks { get; set; } = new List<AcademicTask>();
    public ICollection<CalendarEvent> CalendarEvents { get; set; } = new List<CalendarEvent>();
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public string FirstName => FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? FullName;

    public string Initials => string.Concat(FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2).Select(p => char.ToUpperInvariant(p[0])));
}
