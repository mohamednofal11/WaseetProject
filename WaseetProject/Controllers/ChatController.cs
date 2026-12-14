using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WaseetProject.BLL.Common;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.ChatViewModel;
using WaseetProject.Security;

namespace WaseetProject.Controllers
{
    [Authorize(Policy = Policies.NonAdmin)]
    [Route("Chat")]
    public class ChatController : BaseController
    {
        private readonly IChatService chat;

        public ChatController(IChatService _chat)
        {
            chat = _chat;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            return View(await chat.GetConversationsAsync(CurrentUserId, ct));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Conversation(int id, CancellationToken ct)
        {
            var result = await chat.GetConversationAsync(CurrentUserId, id, ct);
            if (!result.Succeeded)
                return MissingPage("المحادثة غير موجودة", "المحادثة دي مش موجودة أو مش من محادثاتك.");
            return View(result.Value);
        }

        [HttpGet("Start/{propertyId:int}")]
        public async Task<IActionResult> Start(int propertyId, CancellationToken ct)
        {
            var found = await chat.FindOrCheckStartAsync(CurrentUserId, propertyId, ct);
            if (!found.Succeeded)
            {
                Toast("error", found.Error!);
                return LocalRedirect(SiteRoutes.Property(propertyId));
            }
            if (found.Value is int existing)
                return LocalRedirect(SiteRoutes.ChatFor(existing));

            var model = await chat.GetNewConversationAsync(CurrentUserId, propertyId, ct);
            if (!model.Succeeded)
            {
                Toast("error", model.Error!);
                return LocalRedirect(SiteRoutes.Property(propertyId));
            }
            return View("Conversation", model.Value);
        }

        [HttpPost("Start/{propertyId:int}")]
        public async Task<IActionResult> StartPost(int propertyId, SendChatMessageViewModel model, CancellationToken ct)
        {
            var result = await chat.StartAsync(CurrentUserId, propertyId, model.Body, ct);
            if (!result.Succeeded)
            {
                Toast("error", result.Error!);
                return LocalRedirect(SiteRoutes.ChatStart(propertyId));
            }
            Toast("success", "اتبعتت رسالتك. هيوصلك إشعار لما صاحب العقار يرد.");
            return LocalRedirect(SiteRoutes.ChatFor(result.Value));
        }

        [HttpPost("{id:int}/Send")]
        public async Task<IActionResult> Send(int id, SendChatMessageViewModel model, CancellationToken ct)
        {
            var result = await chat.SendAsync(CurrentUserId, id, model.Body, ct);
            var wantsJson = Request.Headers.Accept.Any(a => a != null && a.Contains("application/json", StringComparison.OrdinalIgnoreCase));

            if (wantsJson)
            {
                if (!result.Succeeded)
                {
                    Response.StatusCode = result.Kind == ServiceErrorKind.NotFound ? StatusCodes.Status404NotFound : StatusCodes.Status400BadRequest;
                    return Json(new { ok = false, error = result.Error });
                }
                return Json(new { ok = true, message = ToJson(result.Value!) });
            }

            if (!result.Succeeded)
            {
                if (result.Kind == ServiceErrorKind.NotFound) return NotFound();
                Toast("error", result.Error!);
            }
            else
            {
                Toast("success", "اتبعتت رسالتك.");
            }
            return LocalRedirect(SiteRoutes.ChatFor(id));
        }

        [HttpGet("{id:int}/Messages")]
        public async Task<IActionResult> Messages(int id, int after, CancellationToken ct)
        {
            var result = await chat.GetMessagesAfterAsync(CurrentUserId, id, after, ct);
            if (!result.Succeeded) return NotFound();
            return Json(new { messages = result.Value!.Select(ToJson) });
        }

        private static object ToJson(ChatMessageViewModel m) => new
        {
            id = m.Id,
            body = m.Body,
            mine = m.Mine,
            time = m.CreatedAt.ToString("yyyy/MM/dd HH:mm", CultureInfo.InvariantCulture),
        };
    }
}
