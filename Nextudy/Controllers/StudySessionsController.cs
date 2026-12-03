using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nextudy.Data;
using Nextudy.Infrastructure;
using Nextudy.Models;
using Nextudy.Services;
using Nextudy.ViewModels;

namespace Nextudy.Controllers;

[Authorize]
public class StudySessionsController(ApplicationDbContext db, StudySessionService sessions, TimeProvider clock) : Controller
{
    public static readonly string[] SuggestedSubjects =
    [
        "Software Engineering", "Database Systems", "Data Structures", "Computer Networks", "Operating Systems",
        "Calculus", "Computer Architecture", "Programming Languages", "Discrete Mathematics", "Statistics"
    ];

    public static readonly string[] SuggestedLocations =
    [
        "CSU Student Center", "University Library", "Engineering Building", "Campus Study Room", "Online Study Session"
    ];

    private DateTime Now => clock.GetUtcNow().UtcDateTime;
    private string UserId => User.GetUserId();

    [HttpGet]
    public async Task<IActionResult> Index(string? search, string? subject, DateTime? date, string availability = "all", string when = "upcoming", CancellationToken ct = default)
    {
        var now = Now;
        var query = db.StudySessions.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = $"%{search.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";
            query = query.Where(s => EF.Functions.ILike(s.Title, term) || EF.Functions.ILike(s.Subject, term)
                                     || (s.CourseCode != null && EF.Functions.ILike(s.CourseCode, term))
                                     || (s.Description != null && EF.Functions.ILike(s.Description, term)));
        }
        if (!string.IsNullOrWhiteSpace(subject)) query = query.Where(s => s.Subject == subject);
        if (date is { } d)
        {
            var from = LocalTime.ToUtc(d.Date);
            var to = LocalTime.ToUtc(d.Date.AddDays(1));
            query = query.Where(s => s.StartTimeUtc >= from && s.StartTimeUtc < to);
        }

        when = when is "past" or "all" ? when : "upcoming";
        query = when switch
        {
            "past" => query.Where(s => s.EndTimeUtc <= now || s.Status == SessionStatus.Cancelled),
            "all" => query,
            _ => query.Where(s => s.EndTimeUtc > now && s.Status == SessionStatus.Scheduled)
        };

        availability = availability is "open" or "full" ? availability : "all";
        if (availability == "open")
            query = query.Where(s => s.Status == SessionStatus.Scheduled && s.StartTimeUtc > now && s.Participants.Count < s.MaxParticipants);
        else if (availability == "full")
            query = query.Where(s => s.Participants.Count >= s.MaxParticipants);

        query = when == "past" ? query.OrderByDescending(s => s.StartTimeUtc) : query.OrderBy(s => s.StartTimeUtc);

        var subjects = await db.StudySessions.AsNoTracking().Select(s => s.Subject).Distinct().ToListAsync(ct);
        var model = new SessionIndexViewModel
        {
            Search = search, Subject = subject, Date = date, Availability = availability, When = when,
            Subjects = subjects.Union(SuggestedSubjects).Order().ToList(),
            Sessions = await query.Take(200).ToCardsAsync(UserId, now, ct)
        };
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Mine(CancellationToken ct)
    {
        var now = Now;
        var userId = UserId;
        var all = await db.StudySessions
            .Where(s => s.OrganizerId == userId || s.Participants.Any(p => p.UserId == userId))
            .OrderBy(s => s.StartTimeUtc)
            .ToCardsAsync(userId, now, ct);

        bool IsPast(SessionCardViewModel c) => c.Status is SessionDisplayStatus.Completed or SessionDisplayStatus.Cancelled;
        return View(new MySessionsViewModel
        {
            Organized = all.Where(c => c.IsOrganizer && !IsPast(c)).ToList(),
            Joined = all.Where(c => !c.IsOrganizer && !IsPast(c)).ToList(),
            Past = all.Where(IsPast).OrderByDescending(c => c.Session.StartTimeUtc).ToList()
        });
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var now = Now;
        var card = (await db.StudySessions.Where(s => s.Id == id).ToCardsAsync(UserId, now, ct)).SingleOrDefault();
        if (card is null) return NotFound();

        var participants = await db.SessionParticipants.AsNoTracking()
            .Where(p => p.StudySessionId == id)
            .OrderBy(p => p.JoinedAtUtc)
            .Select(p => new { p.User!.FullName, p.User.Major, p.UserId, p.JoinedAtUtc })
            .ToListAsync(ct);

        string? blocked = card.IsJoined || card.CanJoin ? null : card.Status switch
        {
            SessionDisplayStatus.Full => "This session is full.",
            SessionDisplayStatus.Cancelled => "This session was cancelled.",
            SessionDisplayStatus.Completed => "This session has ended.",
            SessionDisplayStatus.InProgress => "Joining closed when the session started.",
            _ => null
        };

        var active = card.Status is SessionDisplayStatus.Open or SessionDisplayStatus.Full;
        return View(new SessionDetailsViewModel
        {
            Card = card,
            Participants = participants.Select(p => new ParticipantViewModel(p.FullName,
                string.Concat(p.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2).Select(x => char.ToUpperInvariant(x[0]))),
                p.Major, p.UserId == card.Session.OrganizerId, p.JoinedAtUtc)).ToList(),
            CanLeave = card.CanWithdraw,
            CanEdit = card.IsOrganizer && active,
            CanCancel = card.IsOrganizer && (active || card.Status == SessionDisplayStatus.InProgress),
            JoinBlockedReason = blocked
        });
    }

    [HttpGet]
    public IActionResult Create(string? subject = null)
    {
        var start = LocalTime.ToLocal(Now).Date.AddDays(1).AddHours(16);
        ViewBag.Subjects = SuggestedSubjects;
        ViewBag.Locations = SuggestedLocations;
        return View(new StudySessionFormViewModel { Subject = subject ?? string.Empty, StartTime = start, EndTime = start.AddHours(2) });
    }

    [HttpPost]
    public async Task<IActionResult> Create(StudySessionFormViewModel model, CancellationToken ct)
    {
        if (model.StartTime is { } start && LocalTime.ToUtc(start) <= Now)
            ModelState.AddModelError(nameof(model.StartTime), "The start time must be in the future.");

        if (!ModelState.IsValid)
        {
            ViewBag.Subjects = SuggestedSubjects;
            ViewBag.Locations = SuggestedLocations;
            return View(model);
        }

        var session = new StudySession { OrganizerId = UserId };
        Apply(model, session);
        await sessions.CreateAsync(session, ct);
        TempData["Success"] = $"Study session \"{session.Title}\" was created. You are registered as the organizer.";
        return RedirectToAction(nameof(Details), new { id = session.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var session = await db.StudySessions.AsNoTracking().Include(s => s.Participants).SingleOrDefaultAsync(s => s.Id == id, ct);
        if (session is null) return NotFound();
        if (session.OrganizerId != UserId) return Forbid();
        if (!IsEditable(session))
        {
            TempData["Error"] = "Only upcoming sessions that are not cancelled can be edited.";
            return RedirectToAction(nameof(Details), new { id });
        }

        ViewBag.Subjects = SuggestedSubjects;
        ViewBag.Locations = SuggestedLocations;
        return View(new StudySessionFormViewModel
        {
            Id = session.Id, Title = session.Title, Description = session.Description, Subject = session.Subject,
            CourseCode = session.CourseCode, Location = session.Location,
            StartTime = LocalTime.ToLocal(session.StartTimeUtc), EndTime = LocalTime.ToLocal(session.EndTimeUtc),
            MaxParticipants = session.MaxParticipants, CurrentParticipants = session.Participants.Count
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, StudySessionFormViewModel model, CancellationToken ct)
    {
        var session = await db.StudySessions.SingleOrDefaultAsync(s => s.Id == id, ct);
        if (session is null) return NotFound();
        if (session.OrganizerId != UserId) return Forbid();
        if (!IsEditable(session))
        {
            TempData["Error"] = "Only upcoming sessions that are not cancelled can be edited.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var count = await db.SessionParticipants.CountAsync(p => p.StudySessionId == id, ct);
        model.Id = id;
        model.CurrentParticipants = count;
        if (model.MaxParticipants is { } max && max < count)
            ModelState.AddModelError(nameof(model.MaxParticipants), $"{count} students have already joined. Capacity cannot be lower than that.");
        if (model.StartTime is { } start && LocalTime.ToUtc(start) <= Now)
            ModelState.AddModelError(nameof(model.StartTime), "The start time must be in the future.");

        if (!ModelState.IsValid)
        {
            ViewBag.Subjects = SuggestedSubjects;
            ViewBag.Locations = SuggestedLocations;
            return View(model);
        }

        Apply(model, session);
        session.UpdatedAtUtc = Now;
        await db.SaveChangesAsync(ct);
        TempData["Success"] = "Session details were updated.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Join(int id, CancellationToken ct)
    {
        var result = await sessions.JoinAsync(id, UserId, ct);
        if (result == JoinResult.NotFound) return NotFound();
        TempData[result == JoinResult.Joined ? "Success" : "Error"] = StudySessionService.JoinMessage(result);
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Leave(int id, string? returnUrl = null, CancellationToken ct = default)
    {
        var result = await sessions.LeaveAsync(id, UserId, ct);
        if (result == LeaveResult.NotFound) return NotFound();
        TempData[result == LeaveResult.Left ? "Success" : "Error"] = StudySessionService.LeaveMessage(result);
        // Return to the page the student withdrew from (Find Sessions, My Sessions, Dashboard), or the session details.
        return !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? LocalRedirect(returnUrl)
            : RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Cancel(int id, CancellationToken ct)
    {
        var session = await db.StudySessions.SingleOrDefaultAsync(s => s.Id == id, ct);
        if (session is null) return NotFound();
        if (session.OrganizerId != UserId) return Forbid();
        if (session.Status == SessionStatus.Cancelled || session.EndTimeUtc <= Now)
        {
            TempData["Error"] = "This session can no longer be cancelled.";
            return RedirectToAction(nameof(Details), new { id });
        }

        await sessions.CancelAsync(session, ct);
        TempData["Success"] = "The session was cancelled. Participants were notified in the app.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var card = (await db.StudySessions.Where(s => s.Id == id).ToCardsAsync(UserId, Now, ct)).SingleOrDefault();
        if (card is null) return NotFound();
        if (!card.IsOrganizer) return Forbid();
        return View(card);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
    {
        var session = await db.StudySessions.SingleOrDefaultAsync(s => s.Id == id, ct);
        if (session is null) return NotFound();
        if (session.OrganizerId != UserId) return Forbid();

        db.StudySessions.Remove(session); // participants cascade
        await db.SaveChangesAsync(ct);
        TempData["Success"] = $"\"{session.Title}\" was deleted.";
        return RedirectToAction(nameof(Mine));
    }

    private bool IsEditable(StudySession s) => s.Status == SessionStatus.Scheduled && s.StartTimeUtc > Now;

    private static void Apply(StudySessionFormViewModel m, StudySession s)
    {
        s.Title = m.Title.Trim();
        s.Description = string.IsNullOrWhiteSpace(m.Description) ? null : m.Description.Trim();
        s.Subject = m.Subject.Trim();
        s.CourseCode = string.IsNullOrWhiteSpace(m.CourseCode) ? null : m.CourseCode.Trim().ToUpperInvariant();
        s.Location = m.Location.Trim();
        s.StartTimeUtc = LocalTime.ToUtc(m.StartTime!.Value);
        s.EndTimeUtc = LocalTime.ToUtc(m.EndTime!.Value);
        s.MaxParticipants = m.MaxParticipants!.Value;
    }
}
