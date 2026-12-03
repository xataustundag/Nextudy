using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nextudy.Data;
using Nextudy.Infrastructure;
using Nextudy.Services;

namespace Nextudy.Controllers;

[Authorize]
public class NotificationsController(ApplicationDbContext db, NotificationService notifications, TimeProvider clock) : Controller
{
    private string UserId => User.GetUserId();

    [HttpGet]
    public async Task<IActionResult> Index(string filter = "all", CancellationToken ct = default)
    {
        var userId = UserId;
        await notifications.SyncRemindersAsync(userId, ct);
        var query = db.Notifications.AsNoTracking().Where(n => n.UserId == userId);
        if (filter == "unread") query = query.Where(n => !n.IsRead);
        ViewBag.Filter = filter == "unread" ? "unread" : "all";
        ViewBag.UnreadCount = await db.Notifications.CountAsync(n => n.UserId == userId && !n.IsRead, ct);
        return View(await query.OrderBy(n => n.IsRead).ThenByDescending(n => n.CreatedAtUtc).Take(100).ToListAsync(ct));
    }

    /// <summary>Marks a notification as read and opens what it refers to.</summary>
    [HttpPost]
    public async Task<IActionResult> Open(int id, CancellationToken ct)
    {
        var userId = UserId;
        var n = await db.Notifications.SingleOrDefaultAsync(x => x.Id == id && x.UserId == userId, ct);
        if (n is null) return NotFound();
        MarkRead(n);
        await db.SaveChangesAsync(ct);
        return !string.IsNullOrEmpty(n.Link) && Url.IsLocalUrl(n.Link) ? LocalRedirect(n.Link) : RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> MarkRead(int id, CancellationToken ct)
    {
        var userId = UserId;
        var n = await db.Notifications.SingleOrDefaultAsync(x => x.Id == id && x.UserId == userId, ct);
        if (n is null) return NotFound();
        MarkRead(n);
        await db.SaveChangesAsync(ct);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> MarkAllRead(CancellationToken ct)
    {
        var userId = UserId;
        var now = clock.GetUtcNow().UtcDateTime;
        var count = await db.Notifications.Where(n => n.UserId == userId && !n.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true).SetProperty(n => n.ReadAtUtc, now), ct);
        TempData["Success"] = count == 0 ? "No unread notifications." : $"Marked {count} notification{(count == 1 ? "" : "s")} as read.";
        return RedirectToAction(nameof(Index));
    }

    private void MarkRead(Models.Notification n)
    {
        if (n.IsRead) return;
        n.IsRead = true;
        n.ReadAtUtc = clock.GetUtcNow().UtcDateTime;
    }
}
