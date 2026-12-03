using WaseetProject.BLL.Common;
using WaseetProject.BLL.ViewModels.PropertyViewModel;

namespace WaseetProject.BLL.Services.Interfaces
{
    // مراجعة الإعلانات عند الأدمن، وكل method بتاخد adminId وبتتأكد إنه أدمن نشط
    public interface IAdminPropertyService
    {
        // الإعلانات (كل الحالات) بالفلاتر، المعلقة الأول، ومعاها عدّادات التابات
        Task<ServiceResult<AdminPropertyListViewModel>> GetListAsync(int adminId, AdminPropertyFilterViewModel filter, CancellationToken ct = default);

        // قبول (Available) أو رفض (Rejected) إعلان وتمييزه (IsFeatured)
        // الإعلان بعد البيع/التأجير/الانتهاء مش بيتراجع، والمرفوض مش بيتميّز
        // سبب الرفض لسه مش متخزن
        Task<ServiceResult> ChangeStatusAsync(int adminId, ChangePropertyStatusViewModel model, CancellationToken ct = default);
    }
}
