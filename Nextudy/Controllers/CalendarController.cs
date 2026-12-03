using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nextudy.Data;
using Nextudy.Infrastructure;
using Nextudy.Models;
using Nextudy.ViewModels;

namespace Nextudy.Controllers;

/// <summary>
/// Monthly calendar built from local database records only: the student's own events, task deadlines,
/// and study sessions they organize or joined (shown through their existing relationships, not copied).
/// </summary>
[Authorize]
public class CalendarController(ApplicationDbContext db, TimeProvider clock) : Controller
{
    private DateTime Now => clock.GetUtcNow().UtcDateTime;
    private string UserId => User.GetUserId();

    [HttpGet]
    public async Task<IActionResult> Index(int? year, int? month, CancellationToken ct)
    {
        var today = LocalTime.TodayLocal(Now);
        var y = year is >= 2000 and <= 2100 ? year.Value : today.Year;
        var m = month is >= 1 and <= 12 ? month.Value : today.Month;

        var first = new DateTime(y, m, 1);
        var gridStart = first.AddDays(-(int)first.DayOfWeek); // weeks start on Sunday
        var gridEnd = gridStart.AddDays(42);
        var fromUtc = LocalTime.ToUtc(gridStart);
        var toUtc = LocalTime.ToUtc(gridEnd);
        var userId = UserId;

        var items = new List<CalendarItem>();

        var sessions = await db.StudySessions.AsNoTracking()
            .Where(s => s.StartTimeUtc >= fromUtc && s.StartTimeUtc < toUtc
                        && (s.OrganizerId == userId || s.Participants.Any(p => p.UserId == userId)))
            .Select(s => new { s.Id, s.Title, s.Subject, s.Location, s.StartTimeUtc, s.Status, IsOrganizer = s.OrganizerId == userId })
            .ToListAsync(ct);
        items.AddRange(sessions.Select(s => new CalendarItem(
            s.Title, "session", s.Status == SessionStatus.Cancelled ? "Study session (cancelled)" : s.IsOrganizer ? "Study session (organizer)" : "Study session (joined)",
            s.StartTimeUtc, Url.Action("Details", "StudySessions", new { id = s.Id })!, s.Status == SessionStatus.Cancelled, $"{s.Subject} · {s.Location}")));

        var events = await db.CalendarEvents.AsNoTracking()
            .Where(e => e.UserId == userId && e.StartTimeUtc >= fromUtc && e.StartTimeUtc < toUtc)
            .ToListAsync(ct);
        items.AddRange(events.Select(e => new CalendarItem(e.Title, e.EventType.ToString().ToLowerInvariant(), TypeLabel(e.EventType),
            e.StartTimeUtc, Url.Action(nameof(Event), new { id = e.Id })!, false, JoinParts(e.Course, e.Location))));

        var tasks = await db.AcademicTasks.AsNoTracking()
            .Where(t => t.UserId == userId && t.DueDateUtc >= fromUtc && t.DueDateUtc < toUtc)
            .ToListAsync(ct);
        items.AddRange(tasks.Select(t => new CalendarItem(t.Title, "task", "Task deadline", t.DueDateUtc,
            Url.Action("Edit", "Tasks", new { id = t.Id })!, t.IsCompleted, t.Course)));

        items = items.OrderBy(i => i.StartUtc).ToList();
        var days = Enumerable.Range(0, 42).Select(i => new CalendarDay
        {
            Date = gridStart.AddDays(i),
            InMonth = gridStart.AddDays(i).Month == m,
            IsToday = gridStart.AddDays(i) == today
        }).ToList();
        foreach (var item in items)
        {
            var date = LocalTime.ToLocal(item.StartUtc).Date;
            var idx = (int)(date - gridStart).TotalDays;
            if (idx is >= 0 and < 42) days[idx].Items.Add(item);
        }

        return View(new CalendarMonthViewModel
        {
            Year = y, Month = m, Days = days,
            MonthItems = items.Where(i => LocalTime.ToLocal(i.StartUtc) is var l && l.Year == y && l.Month == m).ToList()
        });
    }

    [HttpGet]
    public async Task<IActionResult> Event(int id, CancellationToken ct)
    {
        var e = await FindOwnedAsync(id, ct, track: false);
        return e is null ? NotFound() : View(e);
    }

    [HttpGet]
    public IActionResult CreateEvent(DateTime? date, CalendarEventType? type)
    {
        var day = date?.Date ?? LocalTime.TodayLocal(Now).AddDays(1);
        return View("EventForm", new CalendarEventFormViewModel { StartTime = day.AddHours(10), EventType = type ?? CalendarEventType.Exam });
    }

    [HttpPost]
    public async Task<IActionResult> CreateEvent(CalendarEventFormViewModel model, CancellationToken ct)
    {
        if (!Enum.IsDefined(model.EventType)) ModelState.AddModelError(nameof(model.EventType), "Choose a valid event type.");
        if (!ModelState.IsValid) return View("EventForm", model);

        var e = new CalendarEvent { UserId = UserId, CreatedAtUtc = Now };
        Apply(model, e);
        db.CalendarEvents.Add(e);
        await db.SaveChangesAsync(ct);
        TempData["Success"] = $"\"{e.Title}\" was added to your calendar.";
        var local = LocalTime.ToLocal(e.StartTimeUtc);
        return RedirectToAction(nameof(Index), new { year = local.Year, month = local.Month });
    }

    [HttpGet]
    public async Task<IActionResult> EditEvent(int id, CancellationToken ct)
    {
        var e = await FindOwnedAsync(id, ct, track: false);
        if (e is null) return NotFound();
        return View("EventForm", new CalendarEventFormViewModel
        {
            Id = e.Id, Title = e.Title, EventType = e.EventType, Course = e.Course, Location = e.Location, Description = e.Description,
            StartTime = LocalTime.ToLocal(e.StartTimeUtc), EndTime = e.EndTimeUtc is { } end ? LocalTime.ToLocal(end) : null
        });
    }

    [HttpPost]
    public async Task<IActionResult> EditEvent(int id, CalendarEventFormViewModel model, CancellationToken ct)
    {
        var e = await FindOwnedAsync(id, ct, track: true);
        if (e is null) return NotFound();
        if (!Enum.IsDefined(model.EventType)) ModelState.AddModelError(nameof(model.EventType), "Choose a valid event type.");
        if (!ModelState.IsValid)
        {
            model.Id = id;
            return View("EventForm", model);
        }

        Apply(model, e);
        e.UpdatedAtUtc = Now;
        await db.SaveChangesAsync(ct);
        TempData["Success"] = "Event updated.";
        return RedirectToAction(nameof(Event), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> DeleteEvent(int id, CancellationToken ct)
    {
        var e = await FindOwnedAsync(id, ct, track: true);
        if (e is null) return NotFound();
        db.CalendarEvents.Remove(e);
        await db.SaveChangesAsync(ct);
        TempData["Success"] = $"\"{e.Title}\" was removed from your calendar.";
        var local = LocalTime.ToLocal(e.StartTimeUtc);
        return RedirectToAction(nameof(Index), new { year = local.Year, month = local.Month });
    }

    public static string TypeLabel(CalendarEventType t) => t switch
    {
        CalendarEventType.Exam => "Exam",
        CalendarEventType.Assignment => "Assignment due",
        CalendarEventType.Class => "Class",
        CalendarEventType.Personal => "Personal",
        _ => "Other"
    };

    private static string? JoinParts(params string?[] parts)
    {
        var p = parts.Where(x => !string.IsNullOrWhiteSpace(x)).ToArray();
        return p.Length == 0 ? null : string.Join(" · ", p);
    }

    private Task<CalendarEvent?> FindOwnedAsync(int id, CancellationToken ct, bool track)
    {
        var userId = UserId;
        var q = db.CalendarEvents.Where(e => e.Id == id && e.UserId == userId);
        if (!track) q = q.AsNoTracking();
        return q.SingleOrDefaultAsync(ct);
    }

    private static void Apply(CalendarEventFormViewModel m, CalendarEvent e)
    {
        e.Title = m.Title.Trim();
        e.EventType = m.EventType;
        e.Course = string.IsNullOrWhiteSpace(m.Course) ? null : m.Course.Trim();
        e.Location = string.IsNullOrWhiteSpace(m.Location) ? null : m.Location.Trim();
        e.Description = string.IsNullOrWhiteSpace(m.Description) ? null : m.Description.Trim();
        e.StartTimeUtc = LocalTime.ToUtc(m.StartTime!.Value);
        e.EndTimeUtc = m.EndTime is { } end ? LocalTime.ToUtc(end) : null;
    }
}
