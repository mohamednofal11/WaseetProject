using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WaseetProject.BLL.Common;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.Security;

namespace WaseetProject.Controllers
{
    
    [Authorize(Policy = Policies.ListingsAccess)]
    public class DashboardController : BaseController
    {
        private readonly IDashboardService dashboard;
        private readonly IOfficeAccessService office;

        public DashboardController(IDashboardService _dashboard, IOfficeAccessService _office)
        {
            dashboard = _dashboard;
            office = _office;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var scope = await office.GetPropertyScopeAsync(CurrentUserId, ct);
            if (!scope.Succeeded)
            {
                
                if (CurrentRole == RoleNames.Agent)
                {
                    TempData["Error"] = scope.Error;
                    return LocalRedirect(SiteRoutes.Profile);
                }
                return FailureResult(scope);
            }

            var access = scope.Value!;
            ViewData["OfficeName"] = access.OfficeName;
            ViewData["CanAdd"] = access.CanAdd;
            ViewData["CanEdit"] = access.CanEdit;
            ViewData["CanDelete"] = access.CanDelete;

            
            return View(access.IsEmployee
                ? await office.GetEmployeeDashboardAsync(access, ct)
                : await dashboard.GetAccountDashboardAsync(CurrentUserId, ct));
        }
    }
}