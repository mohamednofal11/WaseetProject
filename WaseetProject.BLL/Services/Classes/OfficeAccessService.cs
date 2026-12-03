using Microsoft.EntityFrameworkCore;
using WaseetProject.BLL.Common;
using WaseetProject.BLL.Mapping;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.DashboardViewModel;
using WaseetProject.DAL.Contexts;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.BLL.Services.Classes
{
    public class OfficeAccessService : IOfficeAccessService
    {
        private const int RecentCount = 5;

        private readonly WaseetDbContext context;

        public OfficeAccessService(WaseetDbContext _context)
        {
            context = _context;
        }

        public async Task<ServiceResult<PropertyScope>> GetPropertyScopeAsync(int userId, CancellationToken ct = default)
        {
            var user = await context.Users.AsNoTracking()
                .Include(u => u.Role)
                .Include(u => u.BrokerProfile).ThenInclude(b => b.Company)
                .FirstOrDefaultAsync(u => u.Id == userId, ct);

            if (user is null || !user.IsActive)
                return ServiceResult<PropertyScope>.Fail(ServiceErrorKind.Forbidden, "الحساب غير متاح.");

            // الناشر العادي: زي ما كان الوضع قبل الموظفين (عقاراته هو وكل الصلاحيات)
            if (user.Role.Name != RoleNames.Agent)
            {
                if (!RoleNames.CanPublish.Contains(user.Role.Name))
                    return ServiceResult<PropertyScope>.Fail(ServiceErrorKind.Forbidden, "هذه الصفحة للناشرين والموظفين فقط.");

                return ServiceResult<PropertyScope>.Ok(new PropertyScope
                {
                    PublisherId = user.Id,
                    CanView = true,
                    CanAdd = true,
                    CanEdit = true,
                    CanDelete = true,
                });
            }

            var profile = user.BrokerProfile;
            if (profile is null || profile.CompanyId is null || !profile.IsMembershipActive)
                return ServiceResult<PropertyScope>.Fail(ServiceErrorKind.Forbidden, "حسابك غير مرتبط بمكتب نشط. تواصل مع صاحب المكتب.");

            var permissions = profile.Permissions.Normalize();
            if (permissions == EmployeePermissions.None)
                return ServiceResult<PropertyScope>.Fail(ServiceErrorKind.Forbidden, "لم يمنحك المكتب أي صلاحيات بعد.");

            // صاحب المكتب: حساب المكتب النشط المربوط بنفس الـ Company
            var ownerId = await context.BrokerProfiles
                .Where(b => b.CompanyId == profile.CompanyId && b.User.Role.Name == RoleNames.Agency && b.User.IsActive)
                .Select(b => (int?)b.UserId)
                .FirstOrDefaultAsync(ct);
            if (ownerId is null)
                return ServiceResult<PropertyScope>.Fail(ServiceErrorKind.Forbidden, "حساب صاحب المكتب غير متاح حاليًا.");

            var manage = permissions.Can(EmployeePermissions.Manage);
            return ServiceResult<PropertyScope>.Ok(new PropertyScope
            {
                PublisherId = ownerId.Value,
                // Manage بيشوف كل عقارات المكتب، غيره بيشوف المسند له بس
                AssignedAgentId = manage ? null : user.Id,
                IsEmployee = true,
                OfficeName = profile.Company?.Name,
                CanView = permissions.Can(EmployeePermissions.View),
                CanAdd = permissions.Can(EmployeePermissions.Add),
                CanEdit = permissions.Can(EmployeePermissions.Edit),
                CanDelete = manage,
            });
        }

        public async Task<AccountDashboardViewModel> GetEmployeeDashboardAsync(PropertyScope scope, CancellationToken ct = default)
        {
            var query = context.Properties.AsNoTracking().Where(p => p.UserId == scope.PublisherId);
            if (scope.AssignedAgentId.HasValue)
            {
                var agentId = scope.AssignedAgentId.Value;
                query = query.Where(p => p.Assignments.Any(x => x.AgentUserId == agentId && x.EndedAt == null));
            }

            var counts = await query
                .GroupBy(p => p.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Status, x => x.Count, ct);

            var totalViews = await query.SumAsync(p => (int?)p.ViewsCount, ct) ?? 0;

            var recent = await query
                .OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id)
                .Take(RecentCount)
                .Include(p => p.PropertyType)
                .Include(p => p.Area)
                .Include(p => p.propertyImages)
                .ToListAsync(ct);

            return new AccountDashboardViewModel
            {
                TotalProperties = counts.Values.Sum(),
                TotalViews = totalViews,
                StatusCounts = counts,
                RecentProperties = recent.Select(PropertyMapper.ToMy).ToList(),
            };
        }
    }
}