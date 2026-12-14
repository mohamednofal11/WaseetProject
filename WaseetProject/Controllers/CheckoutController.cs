using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WaseetProject.BLL.Common;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.PaymentViewModel;
using WaseetProject.Models;
using WaseetProject.Security;

namespace WaseetProject.Controllers
{
    [Authorize]
    public class CheckoutController : BaseController
    {
        private readonly IPaymentService payments;

        public CheckoutController(IPaymentService _payments)
        {
            payments = _payments;
        }

        [HttpGet("/Checkout/{propertyId:int}")]
        [Authorize(Policy = Policies.NonAdmin)]
        public async Task<IActionResult> Index(int propertyId, CancellationToken ct)
        {
            var summary = await payments.GetCheckoutAsync(CurrentUserId, propertyId, ct);
            if (!summary.Succeeded)
                return MissingPage("الشراء غير متاح", summary.Error!);

            return View(new CheckoutPageViewModel { Summary = summary.Value! });
        }

        [HttpPost("/Checkout/{propertyId:int}")]
        [Authorize(Policy = Policies.NonAdmin)]
        public async Task<IActionResult> Pay(int propertyId, CheckoutFormViewModel form, CancellationToken ct)
        {
            var result = await payments.PayAsync(CurrentUserId, propertyId, form, ct);
            ModelState.Clear();

            if (result.Succeeded)
            {
                Toast("success", "تم الدفع بنجاح. ده إيصال العملية.");
                return LocalRedirect(SiteRoutes.Receipt(result.Value!));
            }

            var summary = await payments.GetCheckoutAsync(CurrentUserId, propertyId, ct);
            if (!summary.Succeeded)
            {
                Toast("warning", result.Error!);
                return MissingPage("الشراء غير متاح", summary.Error!);
            }

            return View("Index", new CheckoutPageViewModel
            {
                Summary = summary.Value!,
                CardName = form.CardName,
                Error = result.Error,
            });
        }

        [HttpGet("/Checkout/Receipt/{reference}")]
        public async Task<IActionResult> Receipt(string reference, CancellationToken ct)
        {
            var isAdmin = CurrentRole == RoleNames.Admin;
            var result = await payments.GetReceiptAsync(CurrentUserId, reference, isAdmin, ct);
            if (!result.Succeeded)
                return MissingPage("الإيصال غير موجود", "تأكد من رقم العملية أو افتح مشترياتك.");
            ViewData["IsAdmin"] = isAdmin;
            return View(result.Value);
        }

        [HttpGet("/Payments/Mine")]
        [Authorize(Policy = Policies.ListingsAccess)]
        public async Task<IActionResult> MyPayments(CancellationToken ct)
        {
            return View(await payments.GetMySalesAsync(CurrentUserId, ct));
        }

        [HttpGet("/Purchases")]
        [Authorize(Policy = Policies.NonAdmin)]
        public async Task<IActionResult> Purchases(CancellationToken ct)
        {
            return View(await payments.GetMyPurchasesAsync(CurrentUserId, ct));
        }
    }
}
