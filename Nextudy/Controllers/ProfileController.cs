using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nextudy.Data;
using Nextudy.Models;
using Nextudy.ViewModels;

namespace Nextudy.Controllers;

[Authorize]
public class ProfileController(ApplicationDbContext db, UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var user = await users.GetUserAsync(User);
        if (user is null) return Challenge();
        return View(await BuildAsync(user, ct));
    }

    [HttpPost]
    public async Task<IActionResult> Index(ProfileViewModel model, CancellationToken ct)
    {
        var user = await users.GetUserAsync(User);
        if (user is null) return Challenge();
        if (!ModelState.IsValid)
        {
            var current = await BuildAsync(user, ct);
            current.FullName = model.FullName;
            current.Major = model.Major;
            return View(current);
        }

        user.FullName = model.FullName.Trim();
        user.Major = string.IsNullOrWhiteSpace(model.Major) ? null : model.Major.Trim();
        await users.UpdateAsync(user);
        TempData["Success"] = "Profile updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> ChangePassword([Bind(Prefix = "Password")] ChangePasswordViewModel model, CancellationToken ct)
    {
        var user = await users.GetUserAsync(User);
        if (user is null) return Challenge();
        if (ModelState.IsValid)
        {
            var result = await users.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
            if (result.Succeeded)
            {
                await signIn.RefreshSignInAsync(user);
                TempData["Success"] = "Password changed.";
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = string.Join(" ", result.Errors.Select(e => e.Code == "PasswordMismatch" ? "Current password is incorrect." : e.Description));
        }
        else
        {
            TempData["Error"] = string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).Distinct());
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task<ProfileViewModel> BuildAsync(ApplicationUser user, CancellationToken ct) => new()
    {
        Email = user.Email ?? string.Empty,
        FullName = user.FullName,
        Major = user.Major,
        MemberSinceUtc = user.CreatedAtUtc,
        SessionsOrganized = await db.StudySessions.CountAsync(s => s.OrganizerId == user.Id, ct),
        SessionsJoined = await db.SessionParticipants.CountAsync(p => p.UserId == user.Id && p.StudySession!.OrganizerId != user.Id, ct),
        TasksCompleted = await db.AcademicTasks.CountAsync(t => t.UserId == user.Id && t.IsCompleted, ct)
    };
}
