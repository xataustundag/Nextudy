using Microsoft.AspNetCore.Mvc;
using Nextudy.Services;

namespace Nextudy.Infrastructure;

/// <summary>Unread count shown in the navigation bar. Syncing here keeps reminders current on every page.</summary>
public class NotificationBellViewComponent(NotificationService notifications, ILogger<NotificationBellViewComponent> logger) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var count = 0;
        try
        {
            var userId = UserClaimsPrincipal.GetUserId();
            await notifications.SyncRemindersAsync(userId);
            count = await notifications.UnreadCountAsync(userId);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Could not load notification count");
        }
        return View("Default", count);
    }
}
