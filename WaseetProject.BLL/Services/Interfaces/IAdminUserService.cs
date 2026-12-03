using WaseetProject.BLL.Common;
using WaseetProject.BLL.ViewModels.UserViewModel;

namespace WaseetProject.BLL.Services.Interfaces
{
    // إدارة المستخدمين عند الأدمن
    public interface IAdminUserService
    {
        Task<ServiceResult<AdminUserListViewModel>> GetUsersAsync(int adminId, AdminUserFilterViewModel filter, CancellationToken ct = default);

        // تفاصيل مستخدم + ملفه المهني + أحدث 100 عقار ليه
        Task<ServiceResult<AdminUserDetailsViewModel>> GetDetailsAsync(int adminId, int userId, CancellationToken ct = default);

        // إيقاف/تفعيل حساب: بيرفض لو الحالة الفعلية غير ExpectedIsActive (Conflict)
        // أو لو الأدمن بيوقف نفسه أو أدمن تاني
        Task<ServiceResult> SetActiveAsync(int adminId, ChangeUserActiveViewModel model, CancellationToken ct = default);

        // توثيق/إلغاء توثيق حساب معلن (مش باحث ولا أدمن)
        Task<ServiceResult> SetVerificationAsync(int adminId, ChangeUserVerificationViewModel model, CancellationToken ct = default);
    }
}
