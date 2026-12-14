using WaseetProject.BLL.Common;
using WaseetProject.BLL.Mapping;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.CompanyViewModel;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Repository.Criteria;
using WaseetProject.DAL.Repository.Interfaces;

namespace WaseetProject.BLL.Services.Classes
{
    public class CompanyService : ICompanyService
    {
        private const int MaxPageSize = 100;

        private readonly ICompanyRepository companies;
        private readonly IUserRepository users;

        public CompanyService(ICompanyRepository _companies, IUserRepository _users)
        {
            companies = _companies;
            users = _users;
        }

        public async Task<ServiceResult<CompanyDetailsViewModel>> GetMyCompanyAsync(int userId, CancellationToken ct = default)
        {
            var user = await users.GetByIdWithDetailsAsync(userId, ct);
            if (user is null || !user.IsActive || user.Role.Name != RoleNames.Agency)
                return ServiceResult<CompanyDetailsViewModel>.Fail(ServiceErrorKind.Forbidden, "بيانات المكتب متاحة لحساب المكتب فقط.");

            var company = user.BrokerProfile?.Company;
            return company is null
                ? ServiceResult<CompanyDetailsViewModel>.Fail(ServiceErrorKind.NotFound, "لم يتم إدخال بيانات المكتب بعد.")
                : ServiceResult<CompanyDetailsViewModel>.Ok(UserMapper.ToCompany(company));
        }

        public async Task<ServiceResult<CompanyDetailsViewModel>> SaveMyCompanyAsync(int userId, EditCompanyViewModel model, CancellationToken ct = default)
        {
            var user = await users.GetByIdWithDetailsAsync(userId, ct);
            if (user is null || !user.IsActive || user.Role.Name != RoleNames.Agency)
                return ServiceResult<CompanyDetailsViewModel>.Fail(ServiceErrorKind.Forbidden, "بيانات المكتب متاحة لحساب المكتب فقط.");

            var company = user.BrokerProfile?.Company;
            if (company is null)
            {
                company = new Company { IsApproved = false };
                if (user.BrokerProfile is null)
                    user.BrokerProfile = new BrokerProfile { UserId = user.Id, IsApproved = false };
                user.BrokerProfile.Company = company;
            }

            company.Name = model.Name.Trim();
            company.Phone = InputNormalizer.NullIfBlank(model.Phone);
            company.Address = InputNormalizer.NullIfBlank(model.Address);
            company.LogoUrl = InputNormalizer.NullIfBlank(model.LogoUrl);

            await users.CompleteAsync();
            return ServiceResult<CompanyDetailsViewModel>.Ok(UserMapper.ToCompany(company));
        }

        public async Task<ServiceResult<AdminCompanyListViewModel>> GetCompaniesAsync(int adminId, AdminCompanyFilterViewModel filter, CancellationToken ct = default)
        {
            var denied = await AdminGuard.CheckAsync<AdminCompanyListViewModel>(users, adminId, ct);
            if (denied is not null) return denied;

            var f = new AdminCompanyFilterViewModel
            {
                Search = InputNormalizer.NullIfBlank(filter.Search),
                IsApproved = filter.IsApproved,
                Page = Math.Max(1, filter.Page),
                PageSize = Math.Clamp(filter.PageSize, 1, MaxPageSize),
            };

            var page = await companies.GetAdminListAsync(new CompanyListCriteria
            {
                Search = f.Search,
                IsApproved = f.IsApproved,
                Page = f.Page,
                PageSize = f.PageSize,
            }, ct);

            return ServiceResult<AdminCompanyListViewModel>.Ok(new AdminCompanyListViewModel
            {
                Items = page.Items.Select(UserMapper.ToAdminCompanyItem).ToList(),
                TotalCount = page.TotalCount,
                Page = f.Page,
                PageSize = f.PageSize,
                Filter = f,
            });
        }

        public async Task<ServiceResult> SetApprovalAsync(int adminId, ChangeCompanyApprovalViewModel model, CancellationToken ct = default)
        {
            var denied = await AdminGuard.CheckAsync(users, adminId, ct);
            if (denied is not null) return denied;

            var company = await companies.GetByIdAsync(model.CompanyId, ct);
            if (company is null)
                return ServiceResult.Fail(ServiceErrorKind.NotFound, "المكتب غير موجود.");

            if (company.IsApproved != model.IsApproved)
            {
                company.IsApproved = model.IsApproved;
                await companies.CompleteAsync();
            }
            return ServiceResult.Ok();
        }
    }
}
