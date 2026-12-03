using System.ComponentModel.DataAnnotations;

namespace WaseetProject.BLL.ViewModels.UserViewModel
{
    // من غير PasswordHash عن قصد
    public class UserProfileViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Phone { get; set; }
        public string? AvatarUrl { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; } = null!;
        public bool IsActive { get; set; }
        public bool IsVerified { get; set; }
        public DateTime CreatedAt { get; set; }

        public BrokerProfileViewModel? BrokerProfile { get; set; }
    }

    // البريد والدور مش بيتعدلوا من هنا
    // رفع الصورة بيتعمل في الـ PL وبعدها بنحط الـ URL في AvatarUrl
    public class EditProfileViewModel
    {
        [Required(ErrorMessage = "الاسم بالكامل مطلوب")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "الاسم يجب أن يكون بين 2 و100 حرف")]
        public string FullName { get; set; } = null!;

        [Required(ErrorMessage = "رقم الموبايل مطلوب")]
        [RegularExpression(@"^(01[0125]\d{8}|\+?201[0125]\d{8})$", ErrorMessage = "أدخل رقم موبايل مصري صحيحًا")]
        public string Phone { get; set; } = null!;

        [MaxLength(500, ErrorMessage = "رابط الصورة لا يزيد عن 500 حرف")]
        public string? AvatarUrl { get; set; }
    }
}
