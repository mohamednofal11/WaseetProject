namespace WaseetProject.DAL.Entities.Enums
{
   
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
