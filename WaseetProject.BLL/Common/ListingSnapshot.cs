using System.Text.Json;
using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.BLL.Common
{
    public class ListingSnapshot
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public ListingType ListingType { get; set; }
        public RentPeriod? RentPeriod { get; set; }
        public decimal SizeM2 { get; set; }
        public int? Bedrooms { get; set; }
        public int? Bathrooms { get; set; }
        public int? Floor { get; set; }
        public FinishingType? FinishingType { get; set; }
        public int PropertyTypeId { get; set; }
        public int AreaId { get; set; }
        public int ImageCount { get; set; }

        public static ListingSnapshot From(Property p) => new()
        {
            Title = p.Title,
            Description = p.Description,
            Price = p.Price,
            ListingType = p.ListingType,
            RentPeriod = p.ListingType == ListingType.Rent ? p.RentPeriod : null,
            SizeM2 = p.SizeM2,
            Bedrooms = p.Bedrooms,
            Bathrooms = p.Bathrooms,
            Floor = p.Floor,
            FinishingType = p.FinishingType,
            PropertyTypeId = p.PropertyTypeId,
            AreaId = p.AreaId,
            ImageCount = p.propertyImages.Count,
        };

        public string ToJson() => JsonSerializer.Serialize(this);

        public static ListingSnapshot? Parse(string? json)
        {
            if (string.IsNullOrWhiteSpace(json)) return null;
            try
            {
                return JsonSerializer.Deserialize<ListingSnapshot>(json);
            }
            catch (JsonException)
            {
                return null;
            }
        }
    }
}
