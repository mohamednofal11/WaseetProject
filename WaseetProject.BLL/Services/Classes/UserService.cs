using WaseetProject.BLL.Common;
using WaseetProject.BLL.Mapping;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.UserViewModel;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Repository.Criteria;
using WaseetProject.DAL.Repository.Interfaces;

namespace WaseetProject.BLL.Services.Classes
{
    public class UserService : IUserService
    {
        private const int AdvertiserPropertiesLimit = 50;

        private readonly IUserRepository users;
        private readonly IGenaricRepository<Company> companies;
        private readonly IPropertyRepository properties;
        private readonly IFavoriteRepository favorites;

        public UserService(IUserRepository _users, IGenaricRepository<Company> _companies,
            IPropertyRepository _properties, IFavoriteRepository _favorites)
        {
            users = _users;
            companies = _companies;
            properties = _properties;
            favorites = _favorites;
        }

        public async Task<ServiceResult<UserProfileViewModel>> GetProfileAsync(int userId, CancellationToken ct = default)
        {
            var user = await users.GetByIdWithDetailsAsync(userId, ct);
            if (user is null)
                return ServiceResult<UserProfileViewModel>.Fail(ServiceErrorKind.NotFound, "الحساب غير موجود.");
            return ServiceResult<UserProfileViewModel>.Ok(UserMapper.ToProfile(user));
        }

        public async Task<ServiceResult<UserProfileViewModel>> UpdateProfileAsync(int userId, EditProfileViewModel model, CancellationToken ct = default)
        {
            var user = await users.GetByIdWithDetailsAsync(userId, ct);
            if (user is null || !user.IsActive)
                return ServiceResult<UserProfileViewModel>.Fail(ServiceErrorKind.NotFound, "الحساب غير موجود.");

            user.FullName = model.FullName.Trim();
            user.Phone = InputNormalizer.Phone(model.Phone);
            user.AvatarUrl = InputNormalizer.NullIfBlank(model.AvatarUrl);

            await users.CompleteAsync();
            return ServiceResult<UserProfileViewModel>.Ok(UserMapper.ToProfile(user));
        }

        public async Task<ServiceResult<BrokerProfileViewModel>> UpdateBrokerProfileAsync(int userId, EditBrokerProfileViewModel model, CancellationToken ct = default)
        {
            var user = await users.GetByIdWithDetailsAsync(userId, ct);
            if (user is null || !user.IsActive)
                return ServiceResult<BrokerProfileViewModel>.Fail(ServiceErrorKind.NotFound, "الحساب غير موجود.");

            if (!RoleNames.CanHaveBrokerProfile.Contains(user.Role.Name))
                return ServiceResult<BrokerProfileViewModel>.Fail(ServiceErrorKind.Forbidden, "الملف المهني متاح للسمسار والمكتب فقط.");

            var whatsapp = InputNormalizer.NullIfBlank(model.Whatsapp);
            if (whatsapp is not null) whatsapp = InputNormalizer.Phone(whatsapp);
            var bio = InputNormalizer.NullIfBlank(model.Bio);

            var profile = user.BrokerProfile;
            if (profile is null)
            {
                // السمسار المستقل ملوش مكتب (CompanyId = null). حساب المكتب لازم يبدأ ببيانات المكتب نفسه
                // (CompanyService.SaveMyCompanyAsync) عشان الملف المهني يتربط بالمكتب.
                Company? company = null;
                if (model.CompanyId.HasValue)
                {
                    company = await companies.GetByIdAsync(model.CompanyId.Value, ct);
                    if (company is null)
                        return ServiceResult<BrokerProfileViewModel>.Fail(ServiceErrorKind.Validation, "المكتب المختار غير موجود.");
                }
                else if (user.Role.Name == RoleNames.Agency)
                {
                    return ServiceResult<BrokerProfileViewModel>.Fail(ServiceErrorKind.Validation, "أدخل بيانات المكتب أولًا.");
                }

                profile = new BrokerProfile
                {
                    UserId = user.Id,
                    CompanyId = company?.Id,
                    Company = company,
                    IsApproved = false,
                };
                user.BrokerProfile = profile;
            }
            else if (model.CompanyId.HasValue && model.CompanyId.Value != profile.CompanyId)
            {
                return ServiceResult<BrokerProfileViewModel>.Fail(ServiceErrorKind.Validation, "تغيير المكتب التابع له يتم من إدارة وسيط.");
            }

            profile.Whatsapp = whatsapp;
            profile.Bio = bio;

            await users.CompleteAsync();
            return ServiceResult<BrokerProfileViewModel>.Ok(UserMapper.ToBroker(profile));
        }

        public async Task<ServiceResult<AdvertiserProfileViewModel>> GetAdvertiserProfileAsync(int advertiserId, int? viewerId, CancellationToken ct = default)
        {
            var user = await users.GetByIdWithDetailsAsync(advertiserId, ct);
            if (user is null || !user.IsActive || user.Role.Name == RoleNames.Admin)
                return ServiceResult<AdvertiserProfileViewModel>.Fail(ServiceErrorKind.NotFound, "المعلن غير موجود.");

            var found = await properties.SearchPublicAsync(new PropertySearchCriteria
            {
                UserId = advertiserId,
                SortBy = PropertySortOrder.Newest,
                Page = 1,
                PageSize = AdvertiserPropertiesLimit,
            }, ct);

            var favoriteIds = viewerId.HasValue
                ? await favorites.GetPropertyIdsAsync(viewerId.Value, ct)
                : new HashSet<int>();

            return ServiceResult<AdvertiserProfileViewModel>.Ok(new AdvertiserProfileViewModel
            {
                Id = user.Id,
                FullName = PropertyMapper.DisplayNameOf(user),
                LogoUrl = PropertyMapper.OfficeLogoOf(user),
                AvatarUrl = user.AvatarUrl,
                RoleName = user.Role.Name,
                IsVerified = user.IsVerified,
                JoinedAt = user.CreatedAt,
                Bio = user.BrokerProfile?.Bio,
                Phone = user.Phone,
                Whatsapp = user.BrokerProfile?.Whatsapp,
                PropertiesCount = found.TotalCount,
                Properties = PropertyMapper.ToCards(found.Items, favoriteIds),
            });
        }
    }
}