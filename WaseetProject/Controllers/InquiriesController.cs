using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.InquiryViewModel;
using WaseetProject.DAL.Entities.Enums;
using WaseetProject.Extensions;
using WaseetProject.Security;

namespace WaseetProject.Controllers
{
    [Authorize]
    public class InquiriesController : BaseController
    {
        private readonly IInquiryService inquiries;

        public InquiriesController(IInquiryService _inquiries)
        {
            inquiries = _inquiries;
        }

        [HttpGet]
        public async Task<IActionResult> Index(InquiryStatus? status, CancellationToken ct)
        {
            var model = await inquiries.GetInboxAsync(CurrentUserId, status, ct);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> SetStatus(int id, InquiryStatus status, InquiryStatus? filter, CancellationToken ct)
        {
            var result = await inquiries.SetStatusAsync(CurrentUserId, id, status, ct);
            if (!result.Succeeded)
                TempData["Error"] = result.Error;

            return RedirectToAction(nameof(Index), new { status = filter });
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Send(SendInquiryViewModel model, CancellationToken ct)
        {
            var back = SiteRoutes.Property(model.PropertyId);

            if (!User.IsAuthenticatedUser())
                return RedirectToAction("Login", "Account", new { returnUrl = back });

            if (!ModelState.IsValid)
            {
                TempData["Error"] = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage ?? "بيانات الرسالة غير صحيحة.";
                TempData["InquiryDraft"] = model.Message;
                return LocalRedirect(back + "#inquiry");
            }

            var result = await inquiries.SendAsync(CurrentUserId, model, ct);
            if (!result.Succeeded)
            {
                TempData["Error"] = result.Error;
                TempData["InquiryDraft"] = model.Message;
                return LocalRedirect(back + "#inquiry");
            }

            TempData["Success"] = "اتبعتت رسالتك للمعلن، وهيتواصل معاك على رقمك أو إيميلك.";
            return LocalRedirect(back);
        }
    }
}