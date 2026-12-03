using System.ComponentModel.DataAnnotations;
using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.BLL.ViewModels.EmployeeViewModel
{
    // الاسم مش EmployeeViewModel عشان اسم الكلاس لو طابق اسم الـ namespace بيعمل تعارض في الكومبايلر

    // أربع خانات اختيار بتتحوّل لـ EmployeePermissions (والـ Normalize بيطبّق القواعد: Manage بيشمل الكل، والإضافة/التعديل معاهم عرض)
    public class EmployeePermissionsInput
    {
        public bool CanView { get; set; } = true;
        public bool CanAdd { get; set; }
        public bool CanEdit { get; set; }
        public bool CanManage { get; set; }

        public EmployeePermissions ToPermissions()
        {
            var p = EmployeePermissions.None;
            if (CanView) p |= EmployeePermissions.View;
            if (CanAdd) p |= EmployeePermissions.Add;
            if (CanEdit) p |= EmployeePermissions.Edit;
            if (CanManage) p |= EmployeePermissions.Manage;
            return p.Normalize();
        }

        public void SetFrom(EmployeePermissions permissions)
        {
            var p = permissions.Normalize();
            CanView = (p & EmployeePermissions.View) != 0;
            CanAdd = (p & EmployeePermissions.Add) != 0;
            CanEdit = (p & EmployeePermissions.Edit) != 0;
            CanManage = (p & EmployeePermissions.Manage) != 0;
        }
    }

    // دعوة موظف: لسه من غير بريد، المكتب بيدّي الموظف كلمة مرور مؤقتة والموظف يغيّرها بعد الدخول
    public class InviteEmployeeViewModel : EmployeePermissionsInput
    {
        [Required(ErrorMessage = "اسم الموظف مطلوب")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "الاسم يجب أن يكون بين 2 و100 حرف")]
        public string FullName { get; set; } = null!;

        [Required(ErrorMessage = "رقم الموبايل مطلوب")]
        [RegularExpression(@"^(01[0125]\d{8}|\+?201[0125]\d{8})$", ErrorMessage = "أدخل رقم موبايل مصري صحيحًا")]
        public string Phone { get; set; } = null!;

        [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
        [EmailAddress(ErrorMessage = "أدخل بريدًا إلكترونيًا صحيحًا")]
        [StringLength(120, ErrorMessage = "البريد لا يزيد عن 120 حرف")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "كلمة المرور المؤقتة مطلوبة")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "كلمة المرور من 8 إلى 100 حرف")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;
    }

    public class EditEmployeePermissionsViewModel : EmployeePermissionsInput
    {
        [Range(1, int.MaxValue)]
        public int EmployeeId { get; set; }

        // للعرض بس (بيتملوا من الـ Service)
        public string? FullName { get; set; }
        public string? Email { get; set; }
    }

    public class EmployeeListItemViewModel
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Phone { get; set; }

        // حساب الموظف نفسه (الإدارة بتوقفه)
        public bool IsAccountActive { get; set; }

        // عضويته في المكتب (المكتب بيوقفها)
        public bool IsMembershipActive { get; set; }

        public EmployeePermissions Permissions { get; set; }
        public int AssignedPropertiesCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class EmployeesPageViewModel
    {
        public string? Search { get; set; }
        public List<EmployeeListItemViewModel> Items { get; set; } = new();
    }

    public class EmployeeOptionViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
    }

    public class AssignablePropertyViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string PropertyTypeName { get; set; } = null!;
        public string AreaName { get; set; } = null!;
        public PropertyStatus Status { get; set; }
        public int? AssignedAgentId { get; set; }
        public string? AssignedAgentName { get; set; }
    }

    // صفحة إسناد العقارات: عقارات المكتب + الموظفين اللي ينفع الإسناد لهم
    public class OfficeAssignmentsViewModel
    {
        // فلتر: موظف معيّن، أو العقارات اللي من غير موظف
        public int? FilterEmployeeId { get; set; }
        public bool OnlyUnassigned { get; set; }

        public List<AssignablePropertyViewModel> Properties { get; set; } = new();
        public List<EmployeeOptionViewModel> Employees { get; set; } = new();
    }
}
