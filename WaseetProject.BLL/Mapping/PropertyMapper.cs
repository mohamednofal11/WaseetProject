using WaseetProject.BLL.ViewModels.PropertyViewModel;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.BLL.Mapping
{
    // تحويل Property لـ ViewModels، وبيفترض إن الـ navigations اتحمّلت من الـ Repository (كل method مكتوب فيها محتاجة إيه)
    public static class PropertyMapper
    {
        public static string? MainImageUrl(Property p)
        {
            return p.propertyImages
                .OrderByDescending(i => i.IsMain).ThenBy(i => i.SortOrder).ThenBy(i => i.Id)
                .Select(i => i.Url)
                .FirstOrDefault();
        }

        // الإيجار بس هو اللي ليه فترة (البيع RentPeriod = null في الداتابيز، والشرط هنا حماية إضافية)
        public static RentPeriod? RentPeriodOf(Property p)
        {
            return p.ListingType == ListingType.Rent ? p.RentPeriod : null;
        }

        // يحتاج: PropertyType.PropertyCategory, Area, User, propertyImages
        // [المكاتب والموظفين] لو المعلن حساب مكتب وله بيانات شركة، الاسم المعروض للزوار هو اسم الشركة.
        // لو الـ BrokerProfile/Company مش متحملين في الاستعلام أو مفيش شركة، بيفضل اسم الحساب.
        public static string DisplayNameOf(User u) => u.BrokerProfile?.Company?.Name ?? u.FullName;

        public static string? OfficeLogoOf(User u) => u.BrokerProfile?.Company?.LogoUrl;

        public static PropertyCardViewModel ToCard(Property p, bool isFavorite)
        {
            return new PropertyCardViewModel
            {
                Id = p.Id,
                Title = p.Title,
                Price = p.Price,
                ListingType = p.ListingType,
                RentPeriod = RentPeriodOf(p),
                SizeM2 = p.SizeM2,
                Bedrooms = p.Bedrooms,
                Bathrooms = p.Bathrooms,
                IsFeatured = p.IsFeatured,
                MainImageUrl = MainImageUrl(p),
                PropertyTypeName = p.PropertyType.Name,
                CategoryName = p.PropertyType.PropertyCategory.Name,
                AreaName = p.Area.Name,
                AdvertiserId = p.UserId,
                AdvertiserName = DisplayNameOf(p.User),
                AdvertiserIsVerified = p.User.IsVerified,
                IsFavorite = isFavorite,
            };
        }

        public static List<PropertyCardViewModel> ToCards(IEnumerable<Property> items, ISet<int> favoriteIds)
        {
            return items.Select(p => ToCard(p, favoriteIds.Contains(p.Id))).ToList();
        }

        public static PropertyImageViewModel ToImage(PropertyImage i)
        {
            return new PropertyImageViewModel { Id = i.Id, Url = i.Url, IsMain = i.IsMain, SortOrder = i.SortOrder };
        }

        public static List<PropertyImageViewModel> OrderedImages(Property p)
        {
            return p.propertyImages
                .OrderByDescending(i => i.IsMain).ThenBy(i => i.SortOrder).ThenBy(i => i.Id)
                .Select(ToImage).ToList();
        }

        // يحتاج: PropertyType.PropertyCategory, Area, User.Role, User.BrokerProfile, propertyImages
        public static PropertyDetailsViewModel ToDetails(Property p, bool isFavorite, List<PropertyCardViewModel> related)
        {
            return new PropertyDetailsViewModel
            {
                Id = p.Id,
                Title = p.Title,
                Description = p.Description,
                Price = p.Price,
                ListingType = p.ListingType,
                Status = p.Status,
                RentPeriod = RentPeriodOf(p),
                SizeM2 = p.SizeM2,
                Bedrooms = p.Bedrooms,
                Bathrooms = p.Bathrooms,
                Floor = p.Floor,
                FinishingType = p.FinishingType,
                IsFeatured = p.IsFeatured,
                ViewsCount = p.ViewsCount,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt,
                PropertyTypeId = p.PropertyTypeId,
                PropertyTypeName = p.PropertyType.Name,
                CategoryId = p.PropertyType.CategoryId,
                CategoryName = p.PropertyType.PropertyCategory.Name,
                AreaId = p.AreaId,
                AreaName = p.Area.Name,
                Latitude = p.Area.Latitude,
                Longitude = p.Area.Longitude,
                Images = OrderedImages(p),
                Advertiser = new PropertyAdvertiserViewModel
                {
                    Id = p.User.Id,
                    FullName = DisplayNameOf(p.User),
                    LogoUrl = OfficeLogoOf(p.User),
                    AvatarUrl = p.User.AvatarUrl,
                    RoleName = p.User.Role.Name,
                    IsVerified = p.User.IsVerified,
                    Phone = p.User.Phone,
                    Whatsapp = p.User.BrokerProfile?.Whatsapp,
                    JoinedAt = p.User.CreatedAt,
                },
                IsFavorite = isFavorite,
                Related = related,
            };
        }

        // يحتاج: PropertyType, Area, propertyImages
        public static MyPropertyViewModel ToMy(Property p)
        {
            return new MyPropertyViewModel
            {
                Id = p.Id,
                Title = p.Title,
                Price = p.Price,
                ListingType = p.ListingType,
                Status = p.Status,
                MainImageUrl = MainImageUrl(p),
                PropertyTypeName = p.PropertyType.Name,
                AreaName = p.Area.Name,
                ViewsCount = p.ViewsCount,
                IsFeatured = p.IsFeatured,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt,
            };
        }

        // يحتاج: Area, User, propertyImages
        public static AdminPropertyListItemViewModel ToAdminItem(Property p)
        {
            return new AdminPropertyListItemViewModel
            {
                Id = p.Id,
                Title = p.Title,
                Price = p.Price,
                ListingType = p.ListingType,
                Status = p.Status,
                AdvertiserName = p.User.FullName,
                AreaName = p.Area.Name,
                MainImageUrl = MainImageUrl(p),
                IsFeatured = p.IsFeatured,
                CreatedAt = p.CreatedAt,
            };
        }
    }
}