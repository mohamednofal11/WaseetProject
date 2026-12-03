using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.BLL.ViewModels.PropertyViewModel
{
    public class PropertyCardViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public decimal Price { get; set; }
        public ListingType ListingType { get; set; }
        public RentPeriod? RentPeriod { get; set; }
        public decimal SizeM2 { get; set; }
        public int? Bedrooms { get; set; }
        public int? Bathrooms { get; set; }
        public bool IsFeatured { get; set; }

        public string? MainImageUrl { get; set; }

        public string PropertyTypeName { get; set; } = null!;
        public string CategoryName { get; set; } = null!;
        public string AreaName { get; set; } = null!;

        public int AdvertiserId { get; set; }
        public string AdvertiserName { get; set; } = null!;
        public bool AdvertiserIsVerified { get; set; }

        public bool IsFavorite { get; set; }
    }
}
