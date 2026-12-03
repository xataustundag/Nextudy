using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Nextudy.Data;
using Nextudy.Models;
using Nextudy.ViewModels;

namespace Nextudy.Controllers;

public class AccountController(
    SignInManager<ApplicationUser> signInManager,
    UserManager<ApplicationUser> userManager,
    DemoMode demo,
    ILogger<AccountController> logger) : Controller
{
    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Dashboard");
        ViewData["DemoMode"] = demo.IsActive;
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        ViewData["DemoMode"] = demo.IsActive;
        if (!ModelState.IsValid) return View(model);

        var result = await signInManager.PasswordSignInAsync(model.Email.Trim(), model.Password, model.RememberMe, lockoutOnFailure: true);
        if (result.Succeeded)
        {
            logger.LogInformation("User signed in");
            return RedirectToLocal(model.ReturnUrl);
        }

        ModelState.AddModelError(string.Empty, result.IsLockedOut
            ? "Too many failed attempts. This account is locked for one minute."
            : "Invalid email or password.");
        model.Password = string.Empty;
        return View(model);
    }

    /// <summary>
    /// LocalDemo only: signs in one of the fictional demo students through the normal password check.
    /// Returns 404 in every other environment, and only accepts the fixed demo e-mail addresses.
    /// </summary>
    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> DemoLogin(string email, string? returnUrl = null)
    {
        if (!demo.IsActive) return NotFound();
        var account = DemoOptions.Accounts.FirstOrDefault(a => string.Equals(a.Email, email, StringComparison.OrdinalIgnoreCase));
        if (account is null) return NotFound();

        if (User.Identity?.IsAuthenticated == true) await signInManager.SignOutAsync();
        var result = await signInManager.PasswordSignInAsync(account.Email, demo.Options.Password, isPersistent: false, lockoutOnFailure: false);
        if (result.Succeeded)
        {
            TempData["Success"] = $"Signed in as demo student {account.FullName}.";
            return RedirectToLocal(returnUrl);
        }

        TempData["Error"] = "Demo sign-in failed. Run ./reset-demo.sh to recreate the demo accounts.";
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Dashboard");
        return View(new RegisterViewModel());
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var email = model.Email.Trim();
        if (await userManager.FindByEmailAsync(email) is not null)
        {
            ModelState.AddModelError(nameof(model.Email), "An account with this email already exists. Try logging in instead.");
            return View(model);
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullName = model.FullName.Trim(),
            Major = string.IsNullOrWhiteSpace(model.Major) ? null : model.Major.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };
        var result = await userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                var key = error.Code.StartsWith("Password") ? nameof(model.Password)
                    : error.Code.Contains("Email") || error.Code.Contains("UserName") ? nameof(model.Email)
                    : string.Empty;
                var message = error.Code is "DuplicateUserName" or "DuplicateEmail"
                    ? "An account with this email already exists. Try logging in instead."
                    : error.Description;
                ModelState.AddModelError(key, message);
            }
            return View(model);
        }

        await signInManager.SignInAsync(user, isPersistent: false);
        TempData["Success"] = $"Welcome to Nextudy, {user.FirstName}! Your account is ready.";
        return RedirectToAction("Index", "Dashboard");
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        TempData["Success"] = "You have been logged out.";
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return View("Error", new ErrorViewModel { StatusCode = 403, Title = "Access denied", Message = "You don't have permission to view this page." });
    }

    private IActionResult RedirectToLocal(string? returnUrl) =>
        !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? LocalRedirect(returnUrl)
            : RedirectToAction("Index", "Dashboard");
}
