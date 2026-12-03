using WaseetProject.BLL.Common;
using WaseetProject.BLL.ViewModels.UserViewModel;

namespace WaseetProject.BLL.Services.Interfaces
{
    // التسجيل والدخول وكلمة المرور
    // الـ Service بيتحقق من البيانات وبيرجّع المستخدم، والـ SignIn بيعمله الـ Controller
    public interface IAuthService
    {
        Task<ServiceResult<CurrentUserViewModel>> RegisterAsync(RegisterViewModel model, CancellationToken ct = default);
        Task<ServiceResult<CurrentUserViewModel>> LoginAsync(LoginViewModel model, CancellationToken ct = default);
        Task<ServiceResult> ChangePasswordAsync(int userId, ChangePasswordViewModel model, CancellationToken ct = default);

        // المستخدم الحالي، أو null لو مش موجود أو الحساب موقوف (عشان الجلسة القديمة تتبطل)
        Task<CurrentUserViewModel?> GetCurrentUserAsync(int userId, CancellationToken ct = default);
    }
}
