using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WaseetProject.BLL.Common;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.PropertyViewModel;
using WaseetProject.DAL.Contexts;
using WaseetProject.DAL.Entities.Enums;
using WaseetProject.DAL.Repository.Classes;
using WaseetProject.DAL.Repository.Interfaces;
using WaseetProject.Extensions;
using WaseetProject.Security;

namespace WaseetProject.PL.Controllers
{
    [Authorize(Policy = Policies.AdminOnly)]
    public class reviewpropController : Controller
    {
        private readonly PropertyRepository properties;
        private readonly WaseetDbContext dbContext;
        private readonly INotificationService notifications;
        private readonly IAdminPropertyService adminProperties;
        public reviewpropController(WaseetDbContext _dbContext, INotificationService _notifications, IAdminPropertyService _adminProperties)
        {
            adminProperties = _adminProperties;
            dbContext = _dbContext;
            properties = new PropertyRepository(dbContext);
            notifications = _notifications;
        }
        public IActionResult Index()
        {
            return RedirectToAction(nameof(propview));
        }
        public async Task<IActionResult>propview()
        {
            var properties = await dbContext.Properties
       .Include(p => p.User)
       .Include(p => p.PropertyType)
       .Include(p => p.Area)
       .Where(p => (p.Status == PropertyStatus.Pending && p.UpdatedAt == null) || p.Status == PropertyStatus.Rejected)
       .OrderBy(p => p.Status)
       .ThenByDescending(p => p.CreatedAt)
       .ToListAsync();

            return View(properties);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, PropertyStatus status)
        {
            var property = await dbContext.Properties.FindAsync(id);
            if (property == null)
                return NotFound();

            if (status is not (PropertyStatus.Pending or PropertyStatus.Available or PropertyStatus.Rejected)
                || property.Status is PropertyStatus.Sold or PropertyStatus.Rented or PropertyStatus.Expired or PropertyStatus.Reserved or PropertyStatus.Suspended)
                return BadRequest(new { success = false });

            property.Status = status;
            property.UpdatedAt = DateTime.Now;
            await dbContext.SaveChangesAsync();

            return Ok(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> approveorder(int id, string? returnUrl, CancellationToken ct)
        {
            var result = await adminProperties.DecideAsync(User.GetRequiredUserId(), id, ListingDecision.Approve, null, ct);
            SetToast(result.Succeeded ? "success" : "error", result.Succeeded ? result.Value! : result.Error!);
            return Back(returnUrl);
        }

        [HttpPost]
        public async Task<IActionResult> rejectorder(int id, string? reason, string? returnUrl, CancellationToken ct)
        {
            var result = await adminProperties.DecideAsync(User.GetRequiredUserId(), id, ListingDecision.Reject, reason, ct);
            SetToast(result.Succeeded ? "success" : "error", result.Succeeded ? result.Value! : result.Error!);
            return Back(returnUrl);
        }

        private IActionResult Back(string? returnUrl)
        {
            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl) && returnUrl.StartsWith("/Admin", StringComparison.OrdinalIgnoreCase))
                return LocalRedirect(returnUrl);
            return RedirectToAction(nameof(propview));
        }

        private void SetToast(string type, string message)
        {
            TempData["Toast"] = $"{type}|{message}";
        }
    }
}
