using WaseetProject.BLL.Common;
using WaseetProject.BLL.ViewModels.PaymentViewModel;

namespace WaseetProject.BLL.Services.Interfaces
{
    public interface IPaymentService
    {
        Task<ServiceResult<CheckoutSummaryViewModel>> GetCheckoutAsync(int buyerId, int propertyId, CancellationToken ct = default);
        Task<ServiceResult<string>> PayAsync(int buyerId, int propertyId, CheckoutFormViewModel form, CancellationToken ct = default);
        Task<ServiceResult<ReceiptViewModel>> GetReceiptAsync(int userId, string reference, bool isAdmin, CancellationToken ct = default);
        Task<List<PaymentItemViewModel>> GetMyPurchasesAsync(int buyerId, CancellationToken ct = default);
        Task<AdminPaymentsViewModel> GetAllAsync(CancellationToken ct = default);
        Task<SellerPaymentsViewModel> GetMySalesAsync(int sellerId, CancellationToken ct = default);
        Task<ServiceResult> RefundAsync(int adminId, int paymentId, CancellationToken ct = default);
    }
}
