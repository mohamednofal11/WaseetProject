using System.ComponentModel.DataAnnotations;

namespace WaseetProject.BLL.ViewModels.UserViewModel
{
    // التسجيل متاح لـ 4 أنواع بس: باحث / مالك / سمسار مستقل / مكتب
    // الموظف بدعوة من المكتب والأدمن مفيش تسجيل عام ليه
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "نوع الحساب مطلوب")]
        [RegularExpression("^(seeker|owner|broker|agency)$", ErrorMessage = "نوع الحساب غير صالح")]
        public string Role { get; set; } = "seeker";

        [Required(ErrorMessage = "الاسم بالكامل مطلوب")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "الاسم يجب أن يكون بين 2 و100 حرف")]
        public string FullName { get; set; } = null!;

        [Required(ErrorMessage = "رقم الموبايل مطلوب")]
        [RegularExpression(@"^(01[0125]\d{8}|\+?201[0125]\d{8})$", ErrorMessage = "أدخل رقم موبايل مصري صحيحًا")]
        public string Phone { get; set; } = null!;

        [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
        [EmailAddress(ErrorMessage = "أدخل بريدًا إلكترونيًا صحيحًا")]
        [StringLength(120, ErrorMessage = "البريد لا يزيد عن 120 حرف")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "كلمة المرور مطلوبة")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "كلمة المرور من 8 إلى 100 حرف")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "تأكيد كلمة المرور مطلوب")]
        [Compare(nameof(Password), ErrorMessage = "كلمتا المرور غير متطابقتين")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = null!;
    }
}
