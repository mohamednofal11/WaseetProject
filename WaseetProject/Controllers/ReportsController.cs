using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.ReportViewModel;
using WaseetProject.Security;

namespace WaseetProject.Controllers
{
    [Authorize(Policy = Policies.NonAdmin)]
    public class ReportsController : BaseController
    {
        private readonly IReportService reports;

        public ReportsController(IReportService _reports)
        {
            reports = _reports;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateReportViewModel model, CancellationToken ct)
        {
            var result = await reports.CreateAsync(CurrentUserId, model, ct);
            ToastResult(result, "وصل بلاغك للإدارة. شكرًا لمساعدتك.");
            return LocalRedirect(SiteRoutes.Property(model.PropertyId));
        }
    }
}
