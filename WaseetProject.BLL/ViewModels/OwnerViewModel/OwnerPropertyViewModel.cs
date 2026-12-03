using System.ComponentModel.DataAnnotations;
using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.BLL.ViewModels.OwnerViewModel
{
    // فورم واحد بيتستخدم في الإضافة والتعديل
    public class OwnerPropertyViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "عنوان الإعلان مطلوب")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "العنوان يجب أن يكون بين 3 و200 حرف")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "وصف العقار مطلوب")]
        [MaxLength(500, ErrorMessage = "الوصف لا يزيد عن 500 حرف")]
        public string Description { get; set; } = string.Empty;

        public ListingType ListingType { get; set; }

        // لو النوع إيجار لازم يتحدد (بنتأكد في الـ Controller)
        public RentPeriod? RentPeriod { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "اختر نوع الوحدة")]
        public int PropertyTypeId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "اختر الحي أو المنطقة")]
        public int AreaId { get; set; }

        [Range(1.0, 1_000_000_000_000.0, ErrorMessage = "السعر يجب أن يكون أكبر من صفر")]
        public decimal Price { get; set; }

        [Range(0.01, 1_000_000.0, ErrorMessage = "المساحة يجب أن تكون أكبر من صفر")]
        public decimal SizeM2 { get; set; }

        [Range(0, 200, ErrorMessage = "عدد غير صحيح")]
        public int? Bedrooms { get; set; }

        [Range(0, 200, ErrorMessage = "عدد غير صحيح")]
        public int? Bathrooms { get; set; }

        [Range(0, 200, ErrorMessage = "عدد غير صحيح")]
        public int? Floor { get; set; }

        public FinishingType? FinishingType { get; set; }
    }
}
