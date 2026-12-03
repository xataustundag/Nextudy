namespace Nextudy.Models;

/// <summary>Join entity between students and study sessions. The composite primary key prevents duplicate participation.</summary>
public class SessionParticipant
{
    public int StudySessionId { get; set; }
    public StudySession? StudySession { get; set; }

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public DateTime JoinedAtUtc { get; set; } = DateTime.UtcNow;
}
