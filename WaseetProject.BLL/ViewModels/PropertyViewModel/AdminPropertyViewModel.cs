using System.ComponentModel.DataAnnotations;
using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.BLL.ViewModels.PropertyViewModel
{
    public class AdminPropertyListItemViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public decimal Price { get; set; }
        public ListingType ListingType { get; set; }
        public PropertyStatus Status { get; set; }
        public string AdvertiserName { get; set; } = null!;
        public string AreaName { get; set; } = null!;
        public string? MainImageUrl { get; set; }
        public bool IsFeatured { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ChangePropertyStatusViewModel
    {
        [Required] public int Id { get; set; }
        [Required] public PropertyStatus Status { get; set; }
        public bool? IsFeatured { get; set; }
    }
}
