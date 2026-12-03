namespace WaseetProject.DAL.Entities.Enums
{
    // صلاحيات موظف المكتب (بتتخزن كرقم واحد في BrokerProfiles.Permissions)
    // View   : يشوف العقارات المسندة له
    // Add    : يضيف عقار جديد باسم المكتب (بيتسند له تلقائي)
    // Edit   : يعدّل العقارات المسندة له
    // Manage : إدارة كاملة لعقارات المكتب كلها (عرض / إضافة / تعديل / حذف)، من غير إدارة الموظفين وبيانات المكتب
    [Flags]
    public enum EmployeePermissions
    {
        None = 0,
        View = 1,
        Add = 2,
        Edit = 4,
        Manage = 8,
    }

    public static class EmployeePermissionsExtensions
    {
        public const EmployeePermissions All =
            EmployeePermissions.View | EmployeePermissions.Add | EmployeePermissions.Edit | EmployeePermissions.Manage;

        // Manage بيشمل كل حاجة، وأي إضافة/تعديل لازم يكون معاه عرض. None معناها مفيش وصول.
        public static EmployeePermissions Normalize(this EmployeePermissions p)
        {
            if ((p & EmployeePermissions.Manage) != 0) return All;
            if ((p & (EmployeePermissions.Add | EmployeePermissions.Edit)) != 0) p |= EmployeePermissions.View;
            return p;
        }

        public static bool Can(this EmployeePermissions p, EmployeePermissions needed)
        {
            return needed != EmployeePermissions.None && (p.Normalize() & needed) == needed;
        }
    }
}
