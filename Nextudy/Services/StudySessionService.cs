using Microsoft.EntityFrameworkCore;
using Nextudy.Data;
using Nextudy.Models;

namespace Nextudy.Services;

public enum JoinResult
{
    Joined,
    NotFound,
    AlreadyJoined,
    Full,
    Cancelled,
    Completed,
    JoiningClosed
}

public enum LeaveResult
{
    Left,
    NotFound,
    NotJoined,
    OrganizerCannotLeave,
    Completed
}

/// <summary>Business rules for study sessions. Capacity checks run under a row lock so concurrent joins cannot overbook.</summary>
public class StudySessionService(ApplicationDbContext db, TimeProvider clock, NotificationService notifications)
{
    public const int MinCapacity = 2;
    public const int MaxCapacity = 50;

    public static SessionDisplayStatus GetDisplayStatus(StudySession s, int participantCount, DateTime nowUtc)
    {
        if (s.Status == SessionStatus.Cancelled) return SessionDisplayStatus.Cancelled;
        if (s.EndTimeUtc <= nowUtc) return SessionDisplayStatus.Completed;
        if (s.StartTimeUtc <= nowUtc) return SessionDisplayStatus.InProgress;
        if (participantCount >= s.MaxParticipants) return SessionDisplayStatus.Full;
        return SessionDisplayStatus.Open;
    }

    /// <summary>Students may join until the session starts.</summary>
    public static bool IsJoiningOpen(StudySession s, DateTime nowUtc) =>
        s.Status == SessionStatus.Scheduled && s.StartTimeUtc > nowUtc;

    public async Task<JoinResult> JoinAsync(int sessionId, string userId, CancellationToken ct = default)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        await using var tx = await db.Database.BeginTransactionAsync(ct);

        // SELECT ... FOR UPDATE serialises concurrent joins for the same session (parameterised, no string concatenation).
        var session = (await db.StudySessions
            .FromSql($"SELECT * FROM \"StudySessions\" WHERE \"Id\" = {sessionId} FOR UPDATE")
            .AsNoTracking()
            .ToListAsync(ct)).SingleOrDefault();

        if (session is null) return JoinResult.NotFound;
        if (session.Status == SessionStatus.Cancelled) return JoinResult.Cancelled;
        if (session.EndTimeUtc <= now) return JoinResult.Completed;
        if (!IsJoiningOpen(session, now)) return JoinResult.JoiningClosed;

        if (await db.SessionParticipants.AnyAsync(p => p.StudySessionId == sessionId && p.UserId == userId, ct))
            return JoinResult.AlreadyJoined;

        var count = await db.SessionParticipants.CountAsync(p => p.StudySessionId == sessionId, ct);
        if (count >= session.MaxParticipants) return JoinResult.Full;

        db.SessionParticipants.Add(new SessionParticipant { StudySessionId = sessionId, UserId = userId, JoinedAtUtc = now });
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // Unique key violation: a parallel request from the same user won the race.
            return JoinResult.AlreadyJoined;
        }

        await tx.CommitAsync(ct);

        var joiner = await db.Users.AsNoTracking().Where(u => u.Id == userId).Select(u => u.FullName).SingleAsync(ct);
        if (session.OrganizerId != userId)
        {
            await notifications.CreateIfMissingAsync(session.OrganizerId, NotificationType.SessionJoined,
                "New participant", $"{joiner} joined \"{session.Title}\" ({count + 1}/{session.MaxParticipants} spots filled).",
                $"/StudySessions/Details/{session.Id}", $"session-joined:{session.Id}:{userId}:{now.Ticks}", ct);
        }
        return JoinResult.Joined;
    }

    public async Task<LeaveResult> LeaveAsync(int sessionId, string userId, CancellationToken ct = default)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var session = await db.StudySessions.AsNoTracking().SingleOrDefaultAsync(s => s.Id == sessionId, ct);
        if (session is null) return LeaveResult.NotFound;
        if (session.OrganizerId == userId) return LeaveResult.OrganizerCannotLeave;
        if (session.EndTimeUtc <= now) return LeaveResult.Completed;

        var participation = await db.SessionParticipants.SingleOrDefaultAsync(p => p.StudySessionId == sessionId && p.UserId == userId, ct);
        if (participation is null) return LeaveResult.NotJoined;

        db.SessionParticipants.Remove(participation);
        await db.SaveChangesAsync(ct);
        return LeaveResult.Left;
    }

    /// <summary>Creates a session and registers the organizer as its first participant.</summary>
    public async Task<StudySession> CreateAsync(StudySession session, CancellationToken ct = default)
    {
        session.CreatedAtUtc = clock.GetUtcNow().UtcDateTime;
        session.Status = SessionStatus.Scheduled;
        session.Participants.Add(new SessionParticipant { UserId = session.OrganizerId, JoinedAtUtc = session.CreatedAtUtc });
        db.StudySessions.Add(session);
        await db.SaveChangesAsync(ct);
        return session;
    }

    public async Task CancelAsync(StudySession session, CancellationToken ct = default)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        session.Status = SessionStatus.Cancelled;
        session.UpdatedAtUtc = now;
        await db.SaveChangesAsync(ct);

        var participantIds = await db.SessionParticipants
            .Where(p => p.StudySessionId == session.Id && p.UserId != session.OrganizerId)
            .Select(p => p.UserId).ToListAsync(ct);
        foreach (var id in participantIds)
        {
            await notifications.CreateIfMissingAsync(id, NotificationType.SessionCancelled, "Session cancelled",
                $"\"{session.Title}\" has been cancelled by the organizer.", $"/StudySessions/Details/{session.Id}",
                $"session-cancelled:{session.Id}", ct);
        }
    }

    public static string JoinMessage(JoinResult r) => r switch
    {
        JoinResult.Joined => "You joined the study session.",
        JoinResult.NotFound => "That study session no longer exists.",
        JoinResult.AlreadyJoined => "You are already a participant in this session.",
        JoinResult.Full => "This session is full. No spots are left.",
        JoinResult.Cancelled => "This session was cancelled and cannot be joined.",
        JoinResult.Completed => "This session has already ended.",
        JoinResult.JoiningClosed => "Joining is closed because the session has already started.",
        _ => "Unable to join the session."
    };

    public static string LeaveMessage(LeaveResult r) => r switch
    {
        LeaveResult.Left => "You withdrew from the study session. Your spot is now open for other students.",
        LeaveResult.NotFound => "That study session no longer exists.",
        LeaveResult.NotJoined => "You are not a participant in this session.",
        LeaveResult.OrganizerCannotLeave => "Organizers cannot withdraw from their own session. Cancel it instead.",
        LeaveResult.Completed => "This session has already ended.",
        _ => "Unable to leave the session."
    };
}
