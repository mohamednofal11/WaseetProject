using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.BLL.ViewModels.PropertyViewModel
{
    public class PropertyDetailsViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public ListingType ListingType { get; set; }
        public PropertyStatus Status { get; set; }
        public RentPeriod? RentPeriod { get; set; }
        public decimal SizeM2 { get; set; }
        public int? Bedrooms { get; set; }
        public int? Bathrooms { get; set; }
        public int? Floor { get; set; }
        public FinishingType? FinishingType { get; set; }
        public bool IsFeatured { get; set; }
        public int ViewsCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public int PropertyTypeId { get; set; }
        public string PropertyTypeName { get; set; } = null!;
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = null!;

        public int AreaId { get; set; }
        public string AreaName { get; set; } = null!;
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        public List<PropertyImageViewModel> Images { get; set; } = new();
        public PropertyAdvertiserViewModel Advertiser { get; set; } = null!;

        public bool IsFavorite { get; set; }

        public List<PropertyCardViewModel> Related { get; set; } = new();
    }

    public class PropertyAdvertiserViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string? AvatarUrl { get; set; }
        // لوجو المكتب (لو المعلن مكتب وله لوجو)
        public string? LogoUrl { get; set; }
        public string RoleName { get; set; } = null!;
        public bool IsVerified { get; set; }
        public string? Phone { get; set; }
        public string? Whatsapp { get; set; }
        public DateTime JoinedAt { get; set; }
    }
}