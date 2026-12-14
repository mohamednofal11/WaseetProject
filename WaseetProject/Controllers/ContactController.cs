using Microsoft.AspNetCore.Mvc;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.ContactViewModel;

namespace WaseetProject.Controllers
{
    [Route("Contact")]
    public class ContactController : BaseController
    {
        private readonly IContactService contactService;

        public ContactController(IContactService _contactService)
        {
            contactService = _contactService;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            return View(await contactService.GetFormAsync(CurrentUserIdOrNull, ct));
        }

        [HttpPost("")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ContactFormViewModel model, string? returnUrl, CancellationToken ct)
        {
            var userId = CurrentUserIdOrNull;
            if (userId.HasValue)
            {
                ModelState.Remove(nameof(ContactFormViewModel.Name));
                ModelState.Remove(nameof(ContactFormViewModel.Email));
            }

            if (ModelState.IsValid)
            {
                var clientKey = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                var result = await contactService.SendAsync(userId, clientKey, model, ct);
                if (result.Succeeded)
                {
                    Toast("success", "وصلتنا رسالتك، وهنرد عليك في أقرب وقت.");
                    return Redirect(Url.IsLocalUrl(returnUrl) ? returnUrl! : "~/");
                }
                ModelState.AddModelError(string.Empty, result.Error ?? "تعذر إرسال الرسالة. حاول مرة أخرى.");
            }

            var form = await contactService.GetFormAsync(userId, ct);
            if (!form.IsSignedIn)
            {
                form.Name = model.Name;
                form.Email = model.Email;
            }
            form.Subject = model.Subject;
            form.Body = model.Body;
            return View(form);
        }
    }
}
