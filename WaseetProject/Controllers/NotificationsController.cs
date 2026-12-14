using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WaseetProject.BLL.Services.Interfaces;

namespace WaseetProject.Controllers
{
  
    [Authorize]
    public class NotificationsController : BaseController
    {
        private readonly INotificationService notifications;

        public NotificationsController(INotificationService _notifications)
        {
            notifications = _notifications;
        }

        
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var model = await notifications.GetForUserAsync(CurrentUserId, ct);
            return View(model);
        }
        
        [HttpPost]
        public async Task<IActionResult> Open(int id, CancellationToken ct)
        {
            var result = await notifications.MarkAsReadAsync(CurrentUserId, id, ct);
            if (!result.Succeeded) return FailureResult(result);

            var target = result.Value;
            if (!string.IsNullOrEmpty(target) && Url.IsLocalUrl(target))
                return LocalRedirect(target);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> MarkAllRead(CancellationToken ct)
        {
            await notifications.MarkAllAsReadAsync(CurrentUserId, ct);
            TempData["Success"] = "تم تعليم كل الإشعارات كمقروءة.";
            return RedirectToAction(nameof(Index));
        }
    }
}