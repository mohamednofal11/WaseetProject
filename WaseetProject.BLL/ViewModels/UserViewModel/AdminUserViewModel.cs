using System.ComponentModel.DataAnnotations;
using WaseetProject.BLL.ViewModels.Common;
using WaseetProject.BLL.ViewModels.PropertyViewModel;

namespace WaseetProject.BLL.ViewModels.UserViewModel
{
    public class AdminUserListItemViewModel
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
        public int PropertiesCount { get; set; }
    }

    public class AdminUserFilterViewModel
    {
        public string? Search { get; set; }
        public int? RoleId { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsVerified { get; set; }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    public class AdminUserListViewModel : PagedResultViewModel<AdminUserListItemViewModel>
    {
        public AdminUserFilterViewModel Filter { get; set; } = new();
        public List<LookupViewModel> Roles { get; set; } = new();
    }

    public class AdminUserDetailsViewModel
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
        public List<MyPropertyViewModel> Properties { get; set; } = new();
    }

    // ExpectedIsActive = الحالة اللي كانت ظاهرة للأدمن وقت الضغط، ولو اتغيرت في الداتابيز الـ Service يرفض
    public class ChangeUserActiveViewModel
    {
        [Required, Range(1, int.MaxValue)]
        public int UserId { get; set; }

        [Required]
        public bool IsActive { get; set; }

        [Required]
        public bool ExpectedIsActive { get; set; }
    }

    // سبب الرفض مطلوب، بس لسه مفيش عمود بيخزّنه فبيتبعت للإشعار/اللوج بس
    public class ChangeUserVerificationViewModel : IValidatableObject
    {
        [Required, Range(1, int.MaxValue)]
        public int UserId { get; set; }

        [Required]
        public bool IsVerified { get; set; }

        [MaxLength(1000, ErrorMessage = "السبب لا يزيد عن 1000 حرف")]
        public string? Reason { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (!IsVerified && string.IsNullOrWhiteSpace(Reason))
                yield return new ValidationResult("سبب الرفض مطلوب", new[] { nameof(Reason) });
        }
    }
}
