using WaseetProject.BLL.Common;
using WaseetProject.BLL.ViewModels.EmployeeViewModel;

namespace WaseetProject.BLL.Services.Interfaces
{
    public static class EmployeeErrors
    {
        // المكتب لسه ماعملش بياناته (الـ Controller بيحوّله لصفحة بيانات المكتب)
        public const string OfficeRequired = "أدخل بيانات المكتب أولًا قبل التعامل مع الموظفين.";
    }

    
    public interface IEmployeeService
    {
       
        Task<ServiceResult<EmployeesPageViewModel>> GetEmployeesAsync(int agencyUserId, string? search, CancellationToken ct = default);

     
        Task<ServiceResult> InviteAsync(int agencyUserId, InviteEmployeeViewModel model, CancellationToken ct = default);

        Task<ServiceResult<EditEmployeePermissionsViewModel>> GetPermissionsAsync(int agencyUserId, int employeeId, CancellationToken ct = default);

     
        Task<ServiceResult> UpdatePermissionsAsync(int agencyUserId, EditEmployeePermissionsViewModel model, CancellationToken ct = default);

        
        Task<ServiceResult> SetActiveAsync(int agencyUserId, int employeeId, bool active, CancellationToken ct = default);

       
        Task<ServiceResult<OfficeAssignmentsViewModel>> GetAssignmentsAsync(int agencyUserId, int? employeeId, bool onlyUnassigned, CancellationToken ct = default);

       
        Task<ServiceResult> AssignPropertyAsync(int agencyUserId, int propertyId, int? employeeId, CancellationToken ct = default);
    }
}
