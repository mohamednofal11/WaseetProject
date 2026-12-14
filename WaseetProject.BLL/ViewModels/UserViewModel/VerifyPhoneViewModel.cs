using System.ComponentModel.DataAnnotations;

namespace WaseetProject.BLL.ViewModels.UserViewModel
{
    public class VerifyPhoneViewModel
    {
        public string? Phone { get; set; }
        public bool IsVerified { get; set; }
        public int ResendAfterSeconds { get; set; }

        [Required(ErrorMessage = "كود التحقق مطلوب")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "الكود يتكون من 6 أرقام")]
        public string Code { get; set; } = string.Empty;
    }
}