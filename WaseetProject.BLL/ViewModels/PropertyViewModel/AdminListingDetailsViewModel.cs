using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.BLL.ViewModels.PropertyViewModel
{
    public enum ListingDecision
    {
        Approve = 1,
        Reject = 2,
        Suspend = 3,
        Republish = 4,
    }

    public class ListingChangeViewModel
    {
        public string Field { get; set; } = null!;
        public string OldValue { get; set; } = null!;
        public string NewValue { get; set; } = null!;
    }

    public class AdminListingDetailsViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public ListingType ListingType { get; set; }
        public RentPeriod? RentPeriod { get; set; }
        public string TypeName { get; set; } = null!;
        public string CategoryName { get; set; } = null!;
        public string AreaName { get; set; } = null!;
        public decimal Price { get; set; }
        public decimal SizeM2 { get; set; }
        public int? Bedrooms { get; set; }
        public int? Bathrooms { get; set; }
        public int? Floor { get; set; }
        public FinishingType? FinishingType { get; set; }
        public PropertyStatus Status { get; set; }
        public bool IsFeatured { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? AdminReason { get; set; }
        public DateTime? AdminDecisionAt { get; set; }
        public List<string> Images { get; set; } = new();

        public int AdvertiserId { get; set; }
        public string AdvertiserName { get; set; } = null!;
        public string AdvertiserRole { get; set; } = null!;
        public string? AdvertiserPhone { get; set; }
        public string AdvertiserEmail { get; set; } = null!;
        public string? OfficeName { get; set; }
        public int AdvertiserListings { get; set; }
        public bool AdvertiserBanned { get; set; }

        public bool IsEdit { get; set; }
        public List<ListingChangeViewModel> Changes { get; set; } = new();

        public List<ListingDecision> AllowedDecisions { get; set; } = new();
    }
}
