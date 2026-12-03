using Microsoft.EntityFrameworkCore;
using WaseetProject.BLL.Common;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.EmployeeViewModel;
using WaseetProject.DAL.Contexts;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.BLL.Services.Classes
{
    public class EmployeeService : IEmployeeService
    {
        private const int MaxAssignmentRows = 300;

        private readonly WaseetDbContext context;
        private readonly IPasswordHasherService hasher;

        public EmployeeService(WaseetDbContext _context, IPasswordHasherService _hasher)
        {
            context = _context;
            hasher = _hasher;
        }

        // المكتب اللي بيشتغل عليه حساب المكتب الحالي

        private sealed record Office(User Owner, Company Company);

        private async Task<ServiceResult<Office>> GetOfficeAsync(int agencyUserId, CancellationToken ct)
        {
            var user = await context.Users
                .Include(u => u.Role)
                .Include(u => u.BrokerProfile).ThenInclude(b => b.Company)
                .FirstOrDefaultAsync(u => u.Id == agencyUserId, ct);

            if (user is null || !user.IsActive || user.Role.Name != RoleNames.Agency)
                return ServiceResult<Office>.Fail(ServiceErrorKind.Forbidden, "إدارة الموظفين متاحة لحساب المكتب فقط.");

            var company = user.BrokerProfile?.Company;
            if (company is null)
                return ServiceResult<Office>.Fail(ServiceErrorKind.NotFound, EmployeeErrors.OfficeRequired);

            return ServiceResult<Office>.Ok(new Office(user, company));
        }

        // ملفات موظفي المكتب ده بس (أي موظف من مكتب تاني مبيظهرش ولا ينفع يتعدّل)
        private IQueryable<BrokerProfile> EmployeeProfiles(int companyId)
        {
            return context.BrokerProfiles
                .Where(b => b.CompanyId == companyId && b.User.Role.Name == RoleNames.Agent);
        }

        private static ServiceResult<T> Forward<T>(ServiceResult failed) => ServiceResult<T>.Fail(failed.Kind, failed.Error!);

        // بيشيل إسناد الموظف من كل عقاراته (بيرجعوا للمكتب)
        private async Task UnassignAllAsync(int agentUserId, CancellationToken ct)
        {
            var current = await context.PropertyAssignments
                .Where(a => a.AgentUserId == agentUserId && a.EndedAt == null)
                .ToListAsync(ct);
            foreach (var assignment in current)
                assignment.EndedAt = DateTime.Now;
        }

        // القائمة

        public async Task<ServiceResult<EmployeesPageViewModel>> GetEmployeesAsync(int agencyUserId, string? search, CancellationToken ct = default)
        {
            var found = await GetOfficeAsync(agencyUserId, ct);
            if (!found.Succeeded) return Forward<EmployeesPageViewModel>(found);

            var term = InputNormalizer.NullIfBlank(search);
            var query = EmployeeProfiles(found.Value!.Company.Id).AsNoTracking();
            if (term is not null)
                query = query.Where(b => b.User.FullName.Contains(term) || b.User.Email.Contains(term));

            var items = await query
                .OrderByDescending(b => b.User.CreatedAt).ThenByDescending(b => b.Id)
                .Select(b => new EmployeeListItemViewModel
                {
                    UserId = b.UserId,
                    FullName = b.User.FullName,
                    Email = b.User.Email,
                    Phone = b.User.Phone,
                    IsAccountActive = b.User.IsActive,
                    IsMembershipActive = b.IsMembershipActive,
                    Permissions = b.Permissions,
                    AssignedPropertiesCount = context.PropertyAssignments.Count(a => a.AgentUserId == b.UserId && a.EndedAt == null),
                    CreatedAt = b.User.CreatedAt,
                })
                .ToListAsync(ct);

            return ServiceResult<EmployeesPageViewModel>.Ok(new EmployeesPageViewModel { Search = term, Items = items });
        }

        // الدعوة

        public async Task<ServiceResult> InviteAsync(int agencyUserId, InviteEmployeeViewModel model, CancellationToken ct = default)
        {
            var found = await GetOfficeAsync(agencyUserId, ct);
            if (!found.Succeeded) return found;
            var office = found.Value!;

            var role = await context.Roles.FirstOrDefaultAsync(r => r.Name == RoleNames.Agent, ct);
            if (role is null)
                return ServiceResult.Fail(ServiceErrorKind.Validation, "نوع حساب الموظف غير متاح حاليًا.");

            var email = InputNormalizer.Email(model.Email);
            const string duplicate = "هذا البريد الإلكتروني مسجل بالفعل. استخدم بريدًا آخر للموظف.";
            if (await context.Users.AnyAsync(u => u.Email == email, ct))
                return ServiceResult.Fail(ServiceErrorKind.Conflict, duplicate);

            var user = new User
            {
                FullName = model.FullName.Trim(),
                Email = email,
                Phone = InputNormalizer.Phone(model.Phone),
                PasswordHash = hasher.Hash(model.Password),
                RoleId = role.Id,
                IsActive = true,
                IsVerified = false,
                CreatedAt = DateTime.Now,
                BrokerProfile = new BrokerProfile
                {
                    CompanyId = office.Company.Id,
                    Permissions = model.ToPermissions(),
                    IsMembershipActive = true,
                },
            };

            context.Users.Add(user);
            try
            {
                await context.SaveChangesAsync(ct);
            }
            catch (DbUpdateException)
            {
                // نفس البريد اتسجّل في نفس اللحظة: الـ unique index على Users.Email هو اللي مسك التاني.
                context.Entry(user).State = EntityState.Detached;
                if (await context.Users.AnyAsync(u => u.Email == email, ct))
                    return ServiceResult.Fail(ServiceErrorKind.Conflict, duplicate);
                throw;
            }

            return ServiceResult.Ok();
        }

        // الصلاحيات

        public async Task<ServiceResult<EditEmployeePermissionsViewModel>> GetPermissionsAsync(int agencyUserId, int employeeId, CancellationToken ct = default)
        {
            var found = await GetOfficeAsync(agencyUserId, ct);
            if (!found.Succeeded) return Forward<EditEmployeePermissionsViewModel>(found);

            var profile = await EmployeeProfiles(found.Value!.Company.Id).AsNoTracking()
                .Include(b => b.User)
                .FirstOrDefaultAsync(b => b.UserId == employeeId, ct);
            if (profile is null)
                return ServiceResult<EditEmployeePermissionsViewModel>.Fail(ServiceErrorKind.NotFound, "الموظف غير موجود في مكتبك.");

            var vm = new EditEmployeePermissionsViewModel
            {
                EmployeeId = profile.UserId,
                FullName = profile.User.FullName,
                Email = profile.User.Email,
            };
            vm.SetFrom(profile.Permissions);
            return ServiceResult<EditEmployeePermissionsViewModel>.Ok(vm);
        }

        public async Task<ServiceResult> UpdatePermissionsAsync(int agencyUserId, EditEmployeePermissionsViewModel model, CancellationToken ct = default)
        {
            var found = await GetOfficeAsync(agencyUserId, ct);
            if (!found.Succeeded) return found;

            var profile = await EmployeeProfiles(found.Value!.Company.Id)
                .FirstOrDefaultAsync(b => b.UserId == model.EmployeeId, ct);
            if (profile is null)
                return ServiceResult.Fail(ServiceErrorKind.NotFound, "الموظف غير موجود في مكتبك.");

            profile.Permissions = model.ToPermissions();

            // من غير أي صلاحية مفيش وصول للعقارات، فالإسنادات بترجع للمكتب
            if (profile.Permissions == EmployeePermissions.None)
                await UnassignAllAsync(profile.UserId, ct);

            await context.SaveChangesAsync(ct);
            return ServiceResult.Ok();
        }

        // الإيقاف والتفعيل

        public async Task<ServiceResult> SetActiveAsync(int agencyUserId, int employeeId, bool active, CancellationToken ct = default)
        {
            var found = await GetOfficeAsync(agencyUserId, ct);
            if (!found.Succeeded) return found;

            var profile = await EmployeeProfiles(found.Value!.Company.Id)
                .FirstOrDefaultAsync(b => b.UserId == employeeId, ct);
            if (profile is null)
                return ServiceResult.Fail(ServiceErrorKind.NotFound, "الموظف غير موجود في مكتبك.");

            // تكرار نفس الحالة مش خطأ
            if (profile.IsMembershipActive != active)
            {
                profile.IsMembershipActive = active;
                if (!active)
                    await UnassignAllAsync(profile.UserId, ct);
                await context.SaveChangesAsync(ct);
            }
            return ServiceResult.Ok();
        }

        // إسناد العقارات

        public async Task<ServiceResult<OfficeAssignmentsViewModel>> GetAssignmentsAsync(int agencyUserId, int? employeeId, bool onlyUnassigned, CancellationToken ct = default)
        {
            var found = await GetOfficeAsync(agencyUserId, ct);
            if (!found.Succeeded) return Forward<OfficeAssignmentsViewModel>(found);
            var office = found.Value!;

            // عقارات المكتب = اللي UserId بتاعها هو حساب المكتب (الموظف لما بيضيف عقار بيتسجّل باسم المكتب)
            var query = context.Properties.AsNoTracking().Where(p => p.UserId == office.Owner.Id);
            if (onlyUnassigned)
            {
                query = query.Where(p => !p.Assignments.Any(a => a.EndedAt == null));
            }
            else if (employeeId.HasValue)
            {
                var id = employeeId.Value;
                query = query.Where(p => p.Assignments.Any(a => a.AgentUserId == id && a.EndedAt == null));
            }

            var properties = await query
                .OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id)
                .Take(MaxAssignmentRows)
                .Select(p => new AssignablePropertyViewModel
                {
                    Id = p.Id,
                    Title = p.Title,
                    PropertyTypeName = p.PropertyType.Name,
                    AreaName = p.Area.Name,
                    Status = p.Status,
                    AssignedAgentId = p.Assignments.Where(a => a.EndedAt == null).Select(a => (int?)a.AgentUserId).FirstOrDefault(),
                    AssignedAgentName = p.Assignments.Where(a => a.EndedAt == null).Select(a => a.AgentUser.FullName).FirstOrDefault(),
                })
                .ToListAsync(ct);

            // الإسناد بس لموظف نشط وعنده صلاحيات
            var employees = await EmployeeProfiles(office.Company.Id).AsNoTracking()
                .Where(b => b.IsMembershipActive && b.User.IsActive && b.Permissions != EmployeePermissions.None)
                .OrderBy(b => b.User.FullName)
                .Select(b => new EmployeeOptionViewModel { Id = b.UserId, FullName = b.User.FullName })
                .ToListAsync(ct);

            return ServiceResult<OfficeAssignmentsViewModel>.Ok(new OfficeAssignmentsViewModel
            {
                FilterEmployeeId = onlyUnassigned ? null : employeeId,
                OnlyUnassigned = onlyUnassigned,
                Properties = properties,
                Employees = employees,
            });
        }

        public async Task<ServiceResult> AssignPropertyAsync(int agencyUserId, int propertyId, int? employeeId, CancellationToken ct = default)
        {
            var found = await GetOfficeAsync(agencyUserId, ct);
            if (!found.Succeeded) return found;
            var office = found.Value!;

            // العقار لازم يكون من عقارات المكتب
            var property = await context.Properties
                .FirstOrDefaultAsync(p => p.Id == propertyId && p.UserId == office.Owner.Id, ct);
            if (property is null)
                return ServiceResult.Fail(ServiceErrorKind.NotFound, "العقار غير موجود في مكتبك.");

            if (employeeId.HasValue)
            {
                var profile = await EmployeeProfiles(office.Company.Id)
                    .Include(b => b.User)
                    .FirstOrDefaultAsync(b => b.UserId == employeeId.Value, ct);
                if (profile is null)
                    return ServiceResult.Fail(ServiceErrorKind.NotFound, "الموظف غير موجود في مكتبك.");

                if (!profile.IsMembershipActive || !profile.User.IsActive || profile.Permissions == EmployeePermissions.None)
                    return ServiceResult.Fail(ServiceErrorKind.Validation, "الموظف موقوف أو من غير صلاحيات، فمينفعش الإسناد له.");
            }

            var current = await context.PropertyAssignments
                .FirstOrDefaultAsync(a => a.PropertyId == property.Id && a.EndedAt == null, ct);

            // نفس الحالة: مفيش حاجة تتغير (مش خطأ)
            if (current?.AgentUserId == employeeId) return ServiceResult.Ok();

            // الإسناد الجديد بعد قفل القديم على مرحلتين جوه transaction، عشان الـ unique index المفلتر (تكليف حالي واحد) ميتعارضش
            await using var tx = await context.Database.BeginTransactionAsync(ct);
            if (current is not null)
            {
                current.EndedAt = DateTime.Now;
                await context.SaveChangesAsync(ct);
            }
            if (employeeId.HasValue)
            {
                context.PropertyAssignments.Add(new PropertyAssignment
                {
                    PropertyId = property.Id,
                    AgentUserId = employeeId.Value,
                    AssignedByUserId = office.Owner.Id,
                    AssignedAt = DateTime.Now,
                });
                await context.SaveChangesAsync(ct);
            }
            await tx.CommitAsync(ct);
            return ServiceResult.Ok();
        }
    }
}
