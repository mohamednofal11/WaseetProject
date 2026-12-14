using Microsoft.AspNetCore.Mvc;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.Extensions;

namespace WaseetProject.ViewComponents
{
    public sealed record NotificationBellModel(int UnreadCount, string Icon);

    public class NotificationBellViewComponent : ViewComponent
    {
        private readonly INotificationService notifications;

        public NotificationBellViewComponent(INotificationService _notifications)
        {
            notifications = _notifications;
        }

        public async Task<IViewComponentResult> InvokeAsync(string icon = "account-bell")
        {
            var userId = UserClaimsPrincipal.GetUserId();
            if (userId is null)
                return Content(string.Empty);

            var count = await notifications.GetUnreadCountAsync(userId.Value, HttpContext.RequestAborted);
            return View(new NotificationBellModel(count, icon));
        }
    }
}