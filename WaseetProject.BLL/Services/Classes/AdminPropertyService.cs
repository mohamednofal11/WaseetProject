using Microsoft.EntityFrameworkCore.Metadata.Internal;
using WaseetProject.BLL.Common;
using WaseetProject.BLL.Mapping;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.PropertyViewModel;
using WaseetProject.DAL.Entities.Enums;
using WaseetProject.DAL.Repository.Criteria;
using WaseetProject.DAL.Repository.Interfaces;

namespace WaseetProject.BLL.Services.Classes
{
    public class AdminPropertyService : IAdminPropertyService
    {
        private const int MaxPageSize = 100;

        private readonly IPropertyRepository properties;
        private readonly IUserRepository users;

        public AdminPropertyService(IPropertyRepository _properties, IUserRepository _users)
        {
            properties = _properties;
            users = _users;
        }



        public async Task<ServiceResult<AdminPropertyListViewModel>> GetListAsync(int adminId, AdminPropertyFilterViewModel filter, CancellationToken ct = default)
        {
            var denied = await AdminGuard.CheckAsync<AdminPropertyListViewModel>(users, adminId, ct);
            if (denied is not null) return denied;

            var f = new AdminPropertyFilterViewModel
            {
                Search = InputNormalizer.NullIfBlank(filter.Search),
                Status = filter.Status,
                ListingType = filter.ListingType,
                Page = Math.Max(1, filter.Page),
                PageSize = Math.Clamp(filter.PageSize, 1, MaxPageSize),
            };

            var page = await properties.GetAdminListAsync(new PropertyAdminCriteria
            {
                Search = f.Search,
                Status = f.Status,
                ListingType = f.ListingType,
                Page = f.Page,
                PageSize = f.PageSize,
            }, ct);

            return ServiceResult<AdminPropertyListViewModel>.Ok(new AdminPropertyListViewModel
            {
                Items = page.Items.Select(PropertyMapper.ToAdminItem).ToList(),
                TotalCount = page.TotalCount,
                Page = f.Page,
                PageSize = f.PageSize,
                Filter = f,
                StatusCounts = await properties.GetStatusCountsAsync(ct),
            });
        }

        public async Task<ServiceResult> ChangeStatusAsync(int adminId, ChangePropertyStatusViewModel model, CancellationToken ct = default)
        {
            var denied = await AdminGuard.CheckAsync(users, adminId, ct);
            if (denied is not null) return denied;

            if (model.Status is not (PropertyStatus.Available or PropertyStatus.Rejected))
                return ServiceResult.Fail(ServiceErrorKind.Validation, "الأدمن يقبل الإعلان أو يرفضه فقط.");

            var property = await properties.GetById(model.Id, ct);
            if (property is null)
                return ServiceResult.Fail(ServiceErrorKind.NotFound, "الإعلان غير موجود.");

            if (property.Status is PropertyStatus.Sold or PropertyStatus.Rented or PropertyStatus.Expired)
                return ServiceResult.Fail(ServiceErrorKind.Validation, "لا يمكن مراجعة إعلان بعد بيعه أو تأجيره أو انتهائه.");

            if (model.Status == PropertyStatus.Rejected && model.IsFeatured == true)
                return ServiceResult.Fail(ServiceErrorKind.Validation, "لا يمكن تمييز إعلان مرفوض.");

            var statusChanged = property.Status != model.Status;
            if (!statusChanged && model.IsFeatured is null)
                return ServiceResult.Fail(ServiceErrorKind.Validation, "الإعلان بالفعل بهذه الحالة.");

            property.Status = model.Status;
            if (model.Status == PropertyStatus.Rejected)
                property.IsFeatured = false;
            else if (model.IsFeatured.HasValue)
                property.IsFeatured = model.IsFeatured.Value;

            await properties.CompleteAsync();
            return ServiceResult.Ok();
        }
    }
}
