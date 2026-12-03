using WaseetProject.DAL.Entities;
using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.DAL.Repository.Criteria
{
    // شروط قائمة الإعلانات عند الأدمن (كل الحالات)
    public class PropertyAdminCriteria
    {
        // بيدوّر في عنوان الإعلان واسم المعلن
        public string? Search { get; set; }
        public PropertyStatus? Status { get; set; }
        public ListingType? ListingType { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    public class UserListCriteria
    {
        // بيدوّر في الاسم والبريد والموبايل
        public string? Search { get; set; }
        public int? RoleId { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsVerified { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    // صف مستخدم في قائمة الأدمن، واسم الدور جاي لوحده لأن User.Role مش متحمّل
    public class UserListRow
    {
        public User User { get; set; } = null!;
        public string RoleName { get; set; } = null!;
        public int PropertiesCount { get; set; }
    }

    public class CompanyListCriteria
    {
        public string? Search { get; set; }
        public bool? IsApproved { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    public class CompanyListRow
    {
        public Company Company { get; set; } = null!;
        public int BrokersCount { get; set; }
    }
}
