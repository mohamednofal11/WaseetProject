using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.BLL.ViewModels.PropertyViewModel
{
    public class MyPropertyViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public decimal Price { get; set; }
        public ListingType ListingType { get; set; }
        public PropertyStatus Status { get; set; }
        public string? MainImageUrl { get; set; }
        public string PropertyTypeName { get; set; } = null!;
        public string AreaName { get; set; } = null!;
        public int ViewsCount { get; set; }
        public bool IsFeatured { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
