using Microsoft.EntityFrameworkCore;
using Nextudy.Models;
using Nextudy.ViewModels;

namespace Nextudy.Services;

public static class SessionQueries
{
    /// <summary>Projects sessions into cards with participant counts calculated by the database.</summary>
    public static async Task<List<SessionCardViewModel>> ToCardsAsync(this IQueryable<StudySession> query, string userId, DateTime nowUtc, CancellationToken ct = default)
    {
        var rows = await query.AsNoTracking()
            .Select(s => new
            {
                Session = s,
                OrganizerName = s.Organizer!.FullName,
                Count = s.Participants.Count,
                Joined = s.Participants.Any(p => p.UserId == userId)
            })
            .ToListAsync(ct);

        return rows.Select(r =>
        {
            var status = StudySessionService.GetDisplayStatus(r.Session, r.Count, nowUtc);
            return new SessionCardViewModel
            {
                Session = r.Session,
                OrganizerName = r.OrganizerName,
                ParticipantCount = r.Count,
                Status = status,
                IsOrganizer = r.Session.OrganizerId == userId,
                IsJoined = r.Joined,
                CanJoin = !r.Joined && status == SessionDisplayStatus.Open
            };
        }).ToList();
    }
}
