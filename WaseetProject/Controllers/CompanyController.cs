using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WaseetProject.BLL.Common;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.CompanyViewModel;
using WaseetProject.Extensions;
using WaseetProject.Security;
using WaseetProject.Storage;

namespace WaseetProject.Controllers
{
    // بيانات المكتب ولوجو المكتب (حساب المكتب بس)
    [Authorize(Policy = Policies.AgencyOnly)]
    public class CompanyController : BaseController
    {
        private readonly ICompanyService companies;
        private readonly ILogoStorage logos;

        public CompanyController(ICompanyService _companies, ILogoStorage _logos)
        {
            companies = _companies;
            logos = _logos;
        }

        [HttpGet]
        public IActionResult Index() => RedirectToAction(nameof(Edit));

        [HttpGet]
        public async Task<IActionResult> Edit(CancellationToken ct)
        {
            var current = await companies.GetMyCompanyAsync(CurrentUserId, ct);
            // NotFound = لسه ماعملش بيانات المكتب، فبنفتح الفورم فاضي
            if (!current.Succeeded && current.Kind != ServiceErrorKind.NotFound) return FailureResult(current);

            var company = current.Value;
            ViewData["Company"] = company;
            return View(company is null
                ? new EditCompanyViewModel()
                : new EditCompanyViewModel { Name = company.Name, Phone = company.Phone, Address = company.Address, LogoUrl = company.LogoUrl });
        }

        [HttpPost, RequestSizeLimit(3 * 1024 * 1024)]
        public async Task<IActionResult> Edit(EditCompanyViewModel model, IFormFile? logo, bool removeLogo, CancellationToken ct)
        {
            var current = await companies.GetMyCompanyAsync(CurrentUserId, ct);
            if (!current.Succeeded && current.Kind != ServiceErrorKind.NotFound) return FailureResult(current);
            ViewData["Company"] = current.Value;
            var oldLogo = current.Value?.LogoUrl;

            // رابط اللوجو مبيجيش من الفورم أبداً (ده كان بيسمح بحط أي رابط خارجي): اللوجو إما الحالي، أو اللي اترفع، أو اتمسح.
            ModelState.Remove(nameof(EditCompanyViewModel.LogoUrl));
            model.LogoUrl = oldLogo;

            string? uploadedUrl = null;
            if (logo is { Length: > 0 })
            {
                var (url, error) = await logos.SaveAsync(logo, CurrentUserId, ct);
                if (error is not null) ModelState.AddModelError("logo", error);
                else uploadedUrl = url;
            }

            if (!ModelState.IsValid)
            {
                logos.DeleteIfOurs(uploadedUrl);
                return View(model);
            }

            if (uploadedUrl is not null) model.LogoUrl = uploadedUrl;
            else if (removeLogo) model.LogoUrl = null;

            var result = await companies.SaveMyCompanyAsync(CurrentUserId, model, ct);
            if (!result.Succeeded)
            {
                logos.DeleteIfOurs(uploadedUrl);
                if (result.Kind != ServiceErrorKind.Validation) return FailureResult(result);

                ModelState.AddServiceError(result);
                model.LogoUrl = oldLogo;
                return View(model);
            }

            if (model.LogoUrl != oldLogo) logos.DeleteIfOurs(oldLogo);

            TempData["Success"] = "تم حفظ بيانات المكتب.";
            return RedirectToAction(nameof(Edit));
        }
    }
}
