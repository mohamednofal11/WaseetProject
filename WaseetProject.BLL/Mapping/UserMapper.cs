using WaseetProject.BLL.ViewModels.CompanyViewModel;
using WaseetProject.BLL.ViewModels.PropertyViewModel;
using WaseetProject.BLL.ViewModels.UserViewModel;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Repository.Criteria;

namespace WaseetProject.BLL.Mapping
{
    // تحويل User / BrokerProfile / Company لـ ViewModels (مفيش PasswordHash بيتنقل)
    public static class UserMapper
    {
        // يحتاج: Role
        public static CurrentUserViewModel ToCurrent(User u)
        {
            return new CurrentUserViewModel
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email,
                AvatarUrl = u.AvatarUrl,
                RoleId = u.RoleId,
                RoleName = u.Role.Name,
                IsVerified = u.IsVerified,
            };
        }

        public static CompanyDetailsViewModel ToCompany(Company c)
        {
            return new CompanyDetailsViewModel
            {
                Id = c.Id,
                Name = c.Name,
                Phone = c.Phone,
                Address = c.Address,
                LogoUrl = c.LogoUrl,
                IsApproved = c.IsApproved,
            };
        }

        // يحتاج: Company (لو موجود)
        public static BrokerProfileViewModel ToBroker(BrokerProfile b)
        {
            return new BrokerProfileViewModel
            {
                Id = b.Id,
                UserId = b.UserId,
                Whatsapp = b.Whatsapp,
                Bio = b.Bio,
                IsApproved = b.IsApproved,
                Company = b.Company is null ? null : ToCompany(b.Company),
            };
        }

        // يحتاج: Role, BrokerProfile.Company
        public static UserProfileViewModel ToProfile(User u)
        {
            return new UserProfileViewModel
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email,
                Phone = u.Phone,
                AvatarUrl = u.AvatarUrl,
                RoleId = u.RoleId,
                RoleName = u.Role.Name,
                IsActive = u.IsActive,
                IsVerified = u.IsVerified,
                CreatedAt = u.CreatedAt,
                BrokerProfile = u.BrokerProfile is null ? null : ToBroker(u.BrokerProfile),
            };
        }

        public static AdminUserListItemViewModel ToAdminListItem(UserListRow row)
        {
            var u = row.User;
            return new AdminUserListItemViewModel
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email,
                Phone = u.Phone,
                AvatarUrl = u.AvatarUrl,
                RoleId = u.RoleId,
                RoleName = row.RoleName,
                IsActive = u.IsActive,
                IsVerified = u.IsVerified,
                CreatedAt = u.CreatedAt,
                PropertiesCount = row.PropertiesCount,
            };
        }

        // يحتاج: Role, BrokerProfile.Company
        public static AdminUserDetailsViewModel ToAdminDetails(User u, List<MyPropertyViewModel> properties)
        {
            return new AdminUserDetailsViewModel
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email,
                Phone = u.Phone,
                AvatarUrl = u.AvatarUrl,
                RoleId = u.RoleId,
                RoleName = u.Role.Name,
                IsActive = u.IsActive,
                IsVerified = u.IsVerified,
                CreatedAt = u.CreatedAt,
                BrokerProfile = u.BrokerProfile is null ? null : ToBroker(u.BrokerProfile),
                Properties = properties,
            };
        }

        public static AdminCompanyListItemViewModel ToAdminCompanyItem(CompanyListRow row)
        {
            var c = row.Company;
            return new AdminCompanyListItemViewModel
            {
                Id = c.Id,
                Name = c.Name,
                Phone = c.Phone,
                Address = c.Address,
                LogoUrl = c.LogoUrl,
                IsApproved = c.IsApproved,
                BrokersCount = row.BrokersCount,
            };
        }
    }
}
