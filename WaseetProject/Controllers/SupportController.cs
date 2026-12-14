using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WaseetProject.BLL.Common;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.ContactViewModel;
using WaseetProject.Security;

namespace WaseetProject.Controllers
{
    [Authorize(Policy = Policies.NonAdmin)]
    [Route("Support")]
    public class SupportController : BaseController
    {
        private readonly IContactService contacts;

        public SupportController(IContactService _contacts)
        {
            contacts = _contacts;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            return View(await contacts.GetMineAsync(CurrentUserId, ct));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Conversation(int id, CancellationToken ct)
        {
            var result = await contacts.GetMineByIdAsync(CurrentUserId, id, ct);
            if (!result.Succeeded) return MissingPage("المحادثة غير موجودة", "ممكن يكون الرابط غلط أو الرسالة مش بتاعتك.");
            return View(result.Value);
        }

        [HttpPost("{id:int}/Send")]
        public async Task<IActionResult> Send(int id, SupportReplyFormViewModel model, CancellationToken ct)
        {
            var result = await contacts.ReplyAsync(CurrentUserId, false, id, model.Body, ct);
            return SupportJson.Reply(this, result, SiteRoutes.SupportFor(id));
        }

        [HttpGet("{id:int}/Messages")]
        public async Task<IActionResult> Messages(int id, int after, CancellationToken ct)
        {
            var result = await contacts.GetRepliesAfterAsync(CurrentUserId, false, id, after, ct);
            if (!result.Succeeded) return NotFound();
            return Json(SupportJson.Poll(result.Value!));
        }
    }

    public static class SupportJson
    {
        public const string AdminLabel = "فريق وسيط";

        public static object Message(SupportReplyViewModel m) => new
        {
            id = m.Id,
            body = m.Body,
            mine = m.Mine,
            who = m.Mine ? "أنت" : m.IsFromAdmin ? AdminLabel : "المرسل",
            time = m.CreatedAt.ToString("yyyy/MM/dd HH:mm", CultureInfo.InvariantCulture),
        };

        public static object Poll(SupportRepliesViewModel v) => new
        {
            closed = v.Closed,
            messages = v.Replies.Select(Message),
        };

        public static IActionResult Reply(BaseController controller, ServiceResult<SupportReplyViewModel> result, string backUrl)
        {
            var wantsJson = controller.Request.Headers.Accept.Any(a => a != null && a.Contains("application/json", StringComparison.OrdinalIgnoreCase));
            if (wantsJson)
            {
                if (!result.Succeeded)
                {
                    controller.Response.StatusCode = result.Kind == ServiceErrorKind.NotFound ? StatusCodes.Status404NotFound : StatusCodes.Status400BadRequest;
                    return controller.Json(new { ok = false, error = result.Error });
                }
                return controller.Json(new { ok = true, message = Message(result.Value!) });
            }

            if (!result.Succeeded && result.Kind == ServiceErrorKind.NotFound) return controller.NotFound();
            controller.TempData["Toast"] = result.Succeeded ? "success|اتبعتت رسالتك." : "error|" + result.Error;
            return controller.LocalRedirect(backUrl);
        }
    }
}
