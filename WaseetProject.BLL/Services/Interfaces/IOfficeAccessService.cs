using WaseetProject.BLL.Common;
using WaseetProject.BLL.ViewModels.DashboardViewModel;

namespace WaseetProject.BLL.Services.Interfaces
{
    // بيحدد المستخدم الحالي يشوف ويعمل إيه في العقارات (لوحة الناشر /Dashboard و /Owner)
    public interface IOfficeAccessService
    {
        // الناشر العادي: عقاراته وكل الصلاحيات.
        // الموظف: حسب صلاحياته في المكتب، وForbidden لو عضويته موقوفة أو معهوش صلاحيات أو المكتب مش متاح.
        Task<ServiceResult<PropertyScope>> GetPropertyScopeAsync(int userId, CancellationToken ct = default);

        // لوحة الموظف (نفس شكل لوحة الناشر بس على نطاقه)
        Task<AccountDashboardViewModel> GetEmployeeDashboardAsync(PropertyScope scope, CancellationToken ct = default);
    }
}
