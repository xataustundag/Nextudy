using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nextudy.Data;
using Nextudy.Infrastructure;
using Nextudy.Models;
using Nextudy.ViewModels;

namespace Nextudy.Controllers;

/// <summary>Private academic tasks. Every query is scoped to the signed-in user; other users' tasks return 404.</summary>
[Authorize]
public class TasksController(ApplicationDbContext db, TimeProvider clock) : Controller
{
    private DateTime Now => clock.GetUtcNow().UtcDateTime;
    private string UserId => User.GetUserId();

    [HttpGet]
    public async Task<IActionResult> Index(string filter = "all", CancellationToken ct = default)
    {
        var now = Now;
        var userId = UserId;
        var mine = db.AcademicTasks.AsNoTracking().Where(t => t.UserId == userId);

        var pending = await mine.CountAsync(t => !t.IsCompleted && t.DueDateUtc >= now, ct);
        var overdue = await mine.CountAsync(t => !t.IsCompleted && t.DueDateUtc < now, ct);
        var completed = await mine.CountAsync(t => t.IsCompleted, ct);

        filter = filter is "pending" or "overdue" or "completed" ? filter : "all";
        var query = filter switch
        {
            "pending" => mine.Where(t => !t.IsCompleted && t.DueDateUtc >= now),
            "overdue" => mine.Where(t => !t.IsCompleted && t.DueDateUtc < now),
            "completed" => mine.Where(t => t.IsCompleted),
            _ => mine
        };
        var tasks = await query.OrderBy(t => t.IsCompleted).ThenBy(t => t.DueDateUtc).ToListAsync(ct);

        return View(new TaskIndexViewModel
        {
            Filter = filter,
            Tasks = tasks.Select(t => new TaskItemViewModel(t, t.GetStatus(now))).ToList(),
            PendingCount = pending, OverdueCount = overdue, CompletedCount = completed
        });
    }

    [HttpGet]
    public IActionResult Create() =>
        View(new TaskFormViewModel { DueDate = LocalTime.ToLocal(Now).Date.AddDays(2).AddHours(23).AddMinutes(59) });

    [HttpPost]
    public async Task<IActionResult> Create(TaskFormViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(model);
        var task = new AcademicTask { UserId = UserId, CreatedAtUtc = Now };
        Apply(model, task);
        db.AcademicTasks.Add(task);
        await db.SaveChangesAsync(ct);
        TempData["Success"] = $"Task \"{task.Title}\" was added.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var task = await FindOwnedAsync(id, ct);
        if (task is null) return NotFound();
        ViewBag.Status = task.GetStatus(Now);
        return View(new TaskFormViewModel
        {
            Id = task.Id, Title = task.Title, Description = task.Description, Course = task.Course,
            DueDate = LocalTime.ToLocal(task.DueDateUtc), Priority = task.Priority, IsCompleted = task.IsCompleted
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, TaskFormViewModel model, CancellationToken ct)
    {
        var task = await FindOwnedAsync(id, ct);
        if (task is null) return NotFound();
        if (!ModelState.IsValid)
        {
            model.Id = id;
            ViewBag.Status = task.GetStatus(Now);
            return View(model);
        }

        Apply(model, task);
        SetCompleted(task, model.IsCompleted);
        task.UpdatedAtUtc = Now;
        await db.SaveChangesAsync(ct);
        TempData["Success"] = "Task updated.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Marks a task completed, or back to pending.</summary>
    [HttpPost]
    public async Task<IActionResult> SetStatus(int id, bool completed, string? returnUrl = null, CancellationToken ct = default)
    {
        var task = await FindOwnedAsync(id, ct);
        if (task is null) return NotFound();
        SetCompleted(task, completed);
        task.UpdatedAtUtc = Now;
        await db.SaveChangesAsync(ct);
        TempData["Success"] = completed ? $"\"{task.Title}\" marked as completed." : $"\"{task.Title}\" reopened.";
        return !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var task = await FindOwnedAsync(id, ct);
        if (task is null) return NotFound();
        db.AcademicTasks.Remove(task);
        await db.SaveChangesAsync(ct);
        TempData["Success"] = $"Task \"{task.Title}\" was deleted.";
        return RedirectToAction(nameof(Index));
    }

    private Task<AcademicTask?> FindOwnedAsync(int id, CancellationToken ct)
    {
        var userId = UserId;
        return db.AcademicTasks.SingleOrDefaultAsync(t => t.Id == id && t.UserId == userId, ct);
    }

    private void SetCompleted(AcademicTask task, bool completed)
    {
        if (completed && !task.IsCompleted) task.CompletedAtUtc = Now;
        if (!completed) task.CompletedAtUtc = null;
        task.IsCompleted = completed;
    }

    private static void Apply(TaskFormViewModel m, AcademicTask t)
    {
        t.Title = m.Title.Trim();
        t.Description = string.IsNullOrWhiteSpace(m.Description) ? null : m.Description.Trim();
        t.Course = string.IsNullOrWhiteSpace(m.Course) ? null : m.Course.Trim();
        t.DueDateUtc = LocalTime.ToUtc(m.DueDate!.Value);
        t.Priority = Enum.IsDefined(m.Priority) ? m.Priority : TaskPriority.Medium;
    }
}
