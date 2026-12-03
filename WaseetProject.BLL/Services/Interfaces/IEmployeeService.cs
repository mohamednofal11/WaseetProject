using WaseetProject.BLL.Common;
using WaseetProject.BLL.ViewModels.EmployeeViewModel;

namespace WaseetProject.BLL.Services.Interfaces
{
    public static class EmployeeErrors
    {
        // المكتب لسه ماعملش بياناته (الـ Controller بيحوّله لصفحة بيانات المكتب)
        public const string OfficeRequired = "أدخل بيانات المكتب أولًا قبل التعامل مع الموظفين.";
    }

    // موظفو المكتب: حساب المكتب (agency) بس هو اللي بيستخدمها.
    // نموذج الملكية: صاحب المكتب = حساب المكتب اللي BrokerProfile بتاعه CompanyId = المكتب،
    // والموظف = حساب بدور agent وBrokerProfile بتاعه على نفس CompanyId. أي موظف من مكتب تاني بيرجع NotFound.
    public interface IEmployeeService
    {
        // لو المكتب لسه ماعملش بياناته الخطأ بيكون EmployeeErrors.OfficeRequired
        Task<ServiceResult<EmployeesPageViewModel>> GetEmployeesAsync(int agencyUserId, string? search, CancellationToken ct = default);

        // بيعمل حساب موظف جديد (دور agent) تابع للمكتب، من غير إرسال بريد
        Task<ServiceResult> InviteAsync(int agencyUserId, InviteEmployeeViewModel model, CancellationToken ct = default);

        Task<ServiceResult<EditEmployeePermissionsViewModel>> GetPermissionsAsync(int agencyUserId, int employeeId, CancellationToken ct = default);

        // لو الصلاحيات بقت None بتتلغي إسنادات الموظف
        Task<ServiceResult> UpdatePermissionsAsync(int agencyUserId, EditEmployeePermissionsViewModel model, CancellationToken ct = default);

        // إيقاف/تفعيل عضوية الموظف في المكتب (إيقافه بيلغي إسنادات الموظف)
        Task<ServiceResult> SetActiveAsync(int agencyUserId, int employeeId, bool active, CancellationToken ct = default);

        // عقارات المكتب + الموظفين المتاحين للإسناد
        Task<ServiceResult<OfficeAssignmentsViewModel>> GetAssignmentsAsync(int agencyUserId, int? employeeId, bool onlyUnassigned, CancellationToken ct = default);

        // employeeId = null يعني رجّع العقار للمكتب (من غير موظف). الإسناد لموظف تاني = إعادة إسناد.
        Task<ServiceResult> AssignPropertyAsync(int agencyUserId, int propertyId, int? employeeId, CancellationToken ct = default);
    }
}
