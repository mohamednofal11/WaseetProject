using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.AdminViewModel;
using WaseetProject.BLL.ViewModels.ContactViewModel;
using WaseetProject.BLL.ViewModels.PropertyViewModel;
using WaseetProject.BLL.ViewModels.UserViewModel;
using WaseetProject.DAL.Entities.Enums;
using WaseetProject.Models;
using WaseetProject.Security;

namespace WaseetProject.Controllers
{
    [Authorize(Policy = Policies.AdminOnly)]
    public class AdminController : BaseController
    {
        private const int UsersPageSize = 20;

        private readonly IAdminPanelService panel;
        private readonly IAdminUserService adminUsers;
        private readonly IReportService reports;
        private readonly IPaymentService payments;
        private readonly IAdminPropertyService adminProperties;
        private readonly IOwnerService owners;
        private readonly IContactService contacts;

        public AdminController(IAdminPanelService _panel, IAdminUserService _adminUsers, IReportService _reports, IPaymentService _payments, IAdminPropertyService _adminProperties, IOwnerService _owners, IContactService _contacts)
        {
            contacts = _contacts;
            adminProperties = _adminProperties;
            owners = _owners;
            panel = _panel;
            adminUsers = _adminUsers;
            reports = _reports;
            payments = _payments;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            return View(await panel.GetDashboardAsync(ct));
        }

        [HttpGet]
        public async Task<IActionResult> Users(string? search, string? role, string? status, string? page, CancellationToken ct)
        {
            ModelState.Clear();
            var filter = new AdminUserFilterViewModel
            {
                Search = string.IsNullOrWhiteSpace(search) ? null : search.Trim(),
                RoleId = int.TryParse(role, NumberStyles.Integer, CultureInfo.InvariantCulture, out var roleId) && roleId > 0 ? roleId : null,
                IsBanned = status switch { "banned" => true, "active" => false, _ => null },
                Page = int.TryParse(page, NumberStyles.Integer, CultureInfo.InvariantCulture, out var p) && p > 0 ? p : 1,
                PageSize = UsersPageSize,
            };

            var result = await adminUsers.GetUsersAsync(CurrentUserId, filter, ct);
            if (!result.Succeeded) return FailureResult(result);

            return View(new AdminUsersPageViewModel
            {
                List = result.Value!,
                Stats = await adminUsers.GetStatsAsync(ct),
                Status = status is "banned" or "active" ? status : null,
                CurrentUserId = CurrentUserId,
            });
        }

        [HttpPost]
        public async Task<IActionResult> Ban(BanUserViewModel model, string? returnUrl, CancellationToken ct)
        {
            var result = await adminUsers.BanAsync(CurrentUserId, model, ct);
            ToastResult(result, "تم إيقاف الحساب وإبلاغ المستخدم بالسبب.");
            return BackTo(returnUrl, nameof(Users));
        }

        [HttpPost]
        public async Task<IActionResult> Unban(int userId, string? returnUrl, CancellationToken ct)
        {
            var result = await adminUsers.UnbanAsync(CurrentUserId, userId, ct);
            ToastResult(result, "تم إلغاء إيقاف الحساب.");
            return BackTo(returnUrl, nameof(Users));
        }

        [HttpGet]
        public async Task<IActionResult> Edits(CancellationToken ct)
        {
            return View(await panel.GetPendingEditsAsync(ct));
        }

        [HttpPost]
        public async Task<IActionResult> ApproveEdit(int id, CancellationToken ct)
        {
            var result = await adminProperties.DecideAsync(CurrentUserId, id, ListingDecision.Approve, null, ct);
            Toast(result.Succeeded ? "success" : "error", result.Succeeded ? "تمت الموافقة على التعديلات ونشر الإعلان." : result.Error!);
            return RedirectToAction(nameof(Edits));
        }

        [HttpPost]
        public async Task<IActionResult> RejectEdit(int id, string? reason, CancellationToken ct)
        {
            var result = await adminProperties.DecideAsync(CurrentUserId, id, ListingDecision.Reject, reason, ct);
            Toast(result.Succeeded ? "success" : "error", result.Succeeded ? "تم رفض التعديلات وإبلاغ صاحب الإعلان." : result.Error!);
            return RedirectToAction(nameof(Edits));
        }

        [HttpGet]
        public async Task<IActionResult> Companies(string? search, CancellationToken ct)
        {
            ViewData["Search"] = search;
            return View(await panel.GetCompaniesAsync(search, ct));
        }

        [HttpPost]
        public async Task<IActionResult> SetCompanyActive(int id, bool active, string? returnUrl, CancellationToken ct)
        {
            var result = await panel.SetCompanyActiveAsync(CurrentUserId, id, active, ct);
            ToastResult(result, active ? "تم تفعيل المكتب." : "تم إيقاف المكتب.");
            return BackTo(returnUrl, nameof(Companies));
        }

        [HttpGet]
        public async Task<IActionResult> Verifications(CancellationToken ct)
        {
            return View(await panel.GetVerificationRequestsAsync(ct));
        }

        [HttpPost]
        public async Task<IActionResult> Verify(int userId, bool approve, string? reason, CancellationToken ct)
        {
            var result = await adminUsers.SetVerificationAsync(CurrentUserId, new ChangeUserVerificationViewModel
            {
                UserId = userId,
                IsVerified = approve,
                Reason = reason,
            }, ct);
            ToastResult(result, approve ? "تم توثيق الحساب وإبلاغ المستخدم." : "تم رفض طلب التوثيق وإبلاغ المستخدم.");
            return RedirectToAction(nameof(Verifications));
        }

        [HttpGet]
        public async Task<IActionResult> Reports(string? status, CancellationToken ct)
        {
            ReportStatus? s = status switch { "new" => ReportStatus.New, "resolved" => ReportStatus.Resolved, _ => null };
            return View(await reports.GetListAsync(s, ct));
        }

        [HttpPost]
        public async Task<IActionResult> ResolveReport(int id, string? returnUrl, CancellationToken ct)
        {
            var result = await reports.ResolveAsync(CurrentUserId, id, ct);
            ToastResult(result, "تم تعليم البلاغ كمحلول.");
            return BackTo(returnUrl, nameof(Reports));
        }

        [HttpPost]
        public async Task<IActionResult> SuspendReportedListing(int id, string? reason, string? returnUrl, CancellationToken ct)
        {
            var result = await reports.SuspendListingAsync(CurrentUserId, id, reason, ct);
            if (result.Succeeded) Toast("success", result.Value!);
            else Toast("error", result.Error ?? "تعذر إيقاف الإعلان.");
            return BackTo(returnUrl, nameof(Reports));
        }

        [HttpGet("Admin/ContactMessages")]
        public async Task<IActionResult> ContactMessages(string? status, string? page, CancellationToken ct)
        {
            ContactMessageStatus? s = status switch { "new" => ContactMessageStatus.New, "progress" => ContactMessageStatus.InProgress, "resolved" => ContactMessageStatus.Resolved, _ => null };
            var p = int.TryParse(page, NumberStyles.None, CultureInfo.InvariantCulture, out var n) && n > 0 ? n : 1;
            var result = await contacts.GetListAsync(CurrentUserId, s, p, ct);
            if (!result.Succeeded) return FailureResult(result);
            return View(result.Value);
        }

        [HttpGet("Admin/ContactMessages/{id:int}")]
        public async Task<IActionResult> ContactMessage(int id, CancellationToken ct)
        {
            var result = await contacts.GetAsync(CurrentUserId, id, ct);
            if (result.Kind == BLL.Common.ServiceErrorKind.NotFound)
                return MissingPage("الرسالة غير موجودة", "ممكن تكون اتمسحت أو الرابط غلط.");
            if (!result.Succeeded) return FailureResult(result);
            return View(result.Value);
        }

        [HttpPost("Admin/ContactMessages/{id:int}/Reply")]
        public async Task<IActionResult> ReplyContactMessage(int id, SupportReplyFormViewModel model, CancellationToken ct)
        {
            var result = await contacts.ReplyAsync(CurrentUserId, true, id, model.Body, ct);
            return SupportJson.Reply(this, result, $"/Admin/ContactMessages/{id}");
        }

        [HttpGet("Admin/ContactMessages/{id:int}/Messages")]
        public async Task<IActionResult> ContactMessageReplies(int id, int after, CancellationToken ct)
        {
            var result = await contacts.GetRepliesAfterAsync(CurrentUserId, true, id, after, ct);
            if (!result.Succeeded) return NotFound();
            return Json(SupportJson.Poll(result.Value!));
        }

        [HttpPost("Admin/ContactMessages/{id:int}/Reopen")]
        public async Task<IActionResult> ReopenContactMessage(int id, CancellationToken ct)
        {
            var result = await contacts.ReopenAsync(CurrentUserId, id, ct);
            ToastResult(result, "اتفتحت المحادثة تاني.");
            return LocalRedirect($"/Admin/ContactMessages/{id}");
        }

        [HttpPost("Admin/ContactMessages/{id:int}/Resolve")]
        public async Task<IActionResult> ResolveContactMessage(int id, string? returnUrl, CancellationToken ct)
        {
            var result = await contacts.ResolveAsync(CurrentUserId, id, ct);
            ToastResult(result, "تم حل المشكلة واتقفلت المحادثة.");
            return BackTo(returnUrl, nameof(ContactMessages));
        }

        [HttpGet]
        public async Task<IActionResult> Payments(CancellationToken ct)
        {
            return View(await payments.GetAllAsync(ct));
        }

        [HttpPost]
        public async Task<IActionResult> Refund(int id, CancellationToken ct)
        {
            var result = await payments.RefundAsync(CurrentUserId, id, ct);
            ToastResult(result, "تم استرداد المبلغ، والعقار رجع متاح تاني.");
            return RedirectToAction(nameof(Payments));
        }

        [HttpGet("Admin/Listings")]
        public async Task<IActionResult> Listings(string? search, string? status, string? type, string? ptype, string? page, CancellationToken ct)
        {
            ModelState.Clear();
            var filter = new AdminPropertyFilterViewModel
            {
                Search = string.IsNullOrWhiteSpace(search) ? null : search.Trim(),
                Status = Enum.TryParse<PropertyStatus>(status, true, out var st) && Enum.IsDefined(st) ? st : null,
                ListingType = Enum.TryParse<ListingType>(type, true, out var lt) && Enum.IsDefined(lt) ? lt : null,
                PropertyTypeId = int.TryParse(ptype, NumberStyles.Integer, CultureInfo.InvariantCulture, out var pt) && pt > 0 ? pt : null,
                Page = int.TryParse(page, NumberStyles.Integer, CultureInfo.InvariantCulture, out var pg) && pg > 0 ? pg : 1,
                PageSize = UsersPageSize,
            };

            var result = await adminProperties.GetListAsync(CurrentUserId, filter, ct);
            if (!result.Succeeded) return FailureResult(result);

            return View(new AdminListingsPageViewModel
            {
                List = result.Value!,
                PropertyTypes = await owners.GetPropertyTypesAsync(),
            });
        }

        [HttpGet("Admin/Listings/{id:int}")]
        public async Task<IActionResult> ListingDetails(int id, string? returnUrl, CancellationToken ct)
        {
            var result = await adminProperties.GetDetailsAsync(CurrentUserId, id, ct);
            if (!result.Succeeded)
                return MissingPage("الإعلان غير موجود", "الإعلان ده مش موجود أو اتمسح.");
            ViewData["ReturnUrl"] = SafeAdminUrl(returnUrl);
            return View(result.Value);
        }

        [HttpPost("Admin/Listings/{id:int}/Decide")]
        public async Task<IActionResult> DecideListing(int id, string? decision, string? reason, string? returnUrl, CancellationToken ct)
        {
            if (!Enum.TryParse<ListingDecision>(decision, true, out var d) || !Enum.IsDefined(d))
            {
                Toast("error", "إجراء غير معروف.");
                return LocalRedirect($"/Admin/Listings/{id}");
            }

            var result = await adminProperties.DecideAsync(CurrentUserId, id, d, reason, ct);
            Toast(result.Succeeded ? "success" : "error", result.Succeeded ? result.Value! : result.Error!);
            var back = SafeAdminUrl(returnUrl);
            return LocalRedirect(back ?? $"/Admin/Listings/{id}");
        }

        private string? SafeAdminUrl(string? returnUrl)
        {
            return !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl) && (returnUrl.StartsWith("/Admin", StringComparison.OrdinalIgnoreCase) || returnUrl.StartsWith("/reviewprop", StringComparison.OrdinalIgnoreCase))
                ? returnUrl
                : null;
        }

        private IActionResult BackTo(string? returnUrl, string action)
        {
            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl) && returnUrl.StartsWith("/Admin", StringComparison.OrdinalIgnoreCase))
                return LocalRedirect(returnUrl);
            return RedirectToAction(action);
        }
    }
}
