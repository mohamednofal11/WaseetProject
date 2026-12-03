using System.ComponentModel.DataAnnotations;

namespace WaseetProject.BLL.ViewModels.CompanyViewModel
{
    // IsApproved الأدمن بس هو اللي بيغيّره، فمش موجود هنا
    // رفع اللوجو بيتعمل في الـ PL وبعدها بنحط الـ URL هنا
    public class EditCompanyViewModel
    {
        [Required(ErrorMessage = "اسم المكتب مطلوب")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "اسم المكتب يجب أن يكون بين 2 و150 حرف")]
        public string Name { get; set; } = null!;

        [MaxLength(20, ErrorMessage = "رقم الهاتف لا يزيد عن 20 حرف")]
        [RegularExpression(@"^\+?[0-9\s\-]{7,20}$", ErrorMessage = "أدخل رقم هاتف صحيحًا")]
        public string? Phone { get; set; }

        [MaxLength(300, ErrorMessage = "العنوان لا يزيد عن 300 حرف")]
        public string? Address { get; set; }

        [MaxLength(500, ErrorMessage = "رابط اللوجو لا يزيد عن 500 حرف")]
        public string? LogoUrl { get; set; }
    }
}
