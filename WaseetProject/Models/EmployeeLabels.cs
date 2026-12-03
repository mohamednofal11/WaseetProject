using WaseetProject.BLL.ViewModels.EmployeeViewModel;
using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.Models
{
    // تسميات صلاحيات وحالة موظف المكتب (بتتستخدم في صفحات الموظفين)
    public static class EmployeeLabels
    {
        public static string Permissions(EmployeePermissions permissions)
        {
            var p = permissions.Normalize();
            if (p == EmployeePermissions.None) return "بدون صلاحيات";
            if ((p & EmployeePermissions.Manage) != 0) return "إدارة كاملة (عرض · إضافة · تعديل · حذف)";

            var parts = new List<string>();
            if ((p & EmployeePermissions.View) != 0) parts.Add("عرض");
            if ((p & EmployeePermissions.Add) != 0) parts.Add("إضافة");
            if ((p & EmployeePermissions.Edit) != 0) parts.Add("تعديل");
            return string.Join(" · ", parts);
        }

        public static string Status(EmployeeListItemViewModel e)
        {
            if (!e.IsAccountActive) return "موقوف من الإدارة";
            return e.IsMembershipActive ? "نشط" : "موقوف من المكتب";
        }

        public static string StatusBadge(EmployeeListItemViewModel e)
        {
            if (!e.IsAccountActive) return "w-badge--rejected";
            return e.IsMembershipActive ? "w-badge--approved" : "w-badge--expired";
        }
    }
}
