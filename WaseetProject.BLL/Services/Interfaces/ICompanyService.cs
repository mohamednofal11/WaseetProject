using WaseetProject.BLL.Common;
using WaseetProject.BLL.ViewModels.CompanyViewModel;

namespace WaseetProject.BLL.Services.Interfaces
{
    // المكاتب: حساب المكتب بيعدّل بياناته والأدمن بيعتمدها
    public interface ICompanyService
    {
        // بيرجّع مكتب حساب المكتب الحالي، NotFound لو لسه ماعملش بياناته
        Task<ServiceResult<CompanyDetailsViewModel>> GetMyCompanyAsync(int userId, CancellationToken ct = default);

        // لو لسه معندوش مكتب بيتعمل له (غير معتمد) ويتربط بحسابه عن طريق BrokerProfile
        // حل مؤقت لحد ما نحدد ازاي المكتب بيتملك
        Task<ServiceResult<CompanyDetailsViewModel>> SaveMyCompanyAsync(int userId, EditCompanyViewModel model, CancellationToken ct = default);

        Task<ServiceResult<AdminCompanyListViewModel>> GetCompaniesAsync(int adminId, AdminCompanyFilterViewModel filter, CancellationToken ct = default);

        // اعتماد/إلغاء اعتماد مكتب، وتكرار نفس الحالة مش خطأ
        Task<ServiceResult> SetApprovalAsync(int adminId, ChangeCompanyApprovalViewModel model, CancellationToken ct = default);
    }
}
