using System.ComponentModel.DataAnnotations;

namespace WaseetProject.BLL.ViewModels.UserViewModel
{
    public class VerifyPhoneViewModel
    {
        [Required(ErrorMessage = "رقم الموبايل مطلوب")]
        [RegularExpression(@"^(01[0125]\d{8}|\+?201[0125]\d{8})$", ErrorMessage = "أدخل رقم موبايل مصري صحيحًا")]
        public string Phone { get; set; } = null!;

        [Required(ErrorMessage = "كود التحقق مطلوب")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "الكود يتكون من 6 أرقام")]
        public string Code { get; set; } = null!;
    }
}
