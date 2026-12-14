using System.ComponentModel.DataAnnotations;
using WaseetProject.DAL.Entities.Enums;

namespace WaseetProject.BLL.ViewModels.PaymentViewModel
{
    public class CheckoutSummaryViewModel
    {
        public int PropertyId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string AreaName { get; set; } = string.Empty;
        public string PropertyTypeName { get; set; } = string.Empty;
        public decimal SizeM2 { get; set; }
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
    }

    public class CheckoutFormViewModel
    {
        [Required(ErrorMessage = "اكتب الاسم كما هو على البطاقة")]
        [StringLength(100, ErrorMessage = "الاسم لا يزيد عن 100 حرف")]
        public string CardName { get; set; } = string.Empty;

        [Required(ErrorMessage = "رقم البطاقة مطلوب")]
        [StringLength(30, ErrorMessage = "رقم البطاقة غير صحيح")]
        public string CardNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "تاريخ الانتهاء مطلوب")]
        [StringLength(7, ErrorMessage = "اكتب التاريخ بالشكل MM/YY")]
        public string Expiry { get; set; } = string.Empty;

        [Required(ErrorMessage = "رمز CVV مطلوب")]
        [StringLength(4, ErrorMessage = "رمز CVV غير صحيح")]
        public string Cvv { get; set; } = string.Empty;
    }

    public class PaymentItemViewModel
    {
        public int Id { get; set; }
        public string Reference { get; set; } = string.Empty;
        public int PropertyId { get; set; }
        public string PropertyTitle { get; set; } = string.Empty;
        public string? BuyerName { get; set; }
        public decimal Amount { get; set; }
        public PaymentStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? PaidAt { get; set; }
        public string? CardLast4 { get; set; }
    }

    public class AdminPaymentItemViewModel : PaymentItemViewModel
    {
        public decimal CommissionAmount { get; set; }
        public decimal NetToAdvertiser { get; set; }
    }

    public class ReceiptViewModel
    {
        public string Reference { get; set; } = string.Empty;
        public int PropertyId { get; set; }
        public string PropertyTitle { get; set; } = string.Empty;
        public string AreaName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public PaymentStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? PaidAt { get; set; }
        public string? CardLast4 { get; set; }
    }

    public class AdminPaymentsViewModel
    {
        public List<AdminPaymentItemViewModel> Items { get; set; } = new();
        public int PaidCount { get; set; }
        public decimal PaidTotal { get; set; }
        public decimal TotalCommission { get; set; }
        public int RefundedCount { get; set; }
        public int FailedCount { get; set; }
    }

    public class SellerPaymentItemViewModel
    {
        public int PropertyId { get; set; }
        public string PropertyTitle { get; set; } = string.Empty;
        public string Reference { get; set; } = string.Empty;
        public DateTime PaidAt { get; set; }
        public decimal NetAmount { get; set; }
    }

    public class SellerPaymentsViewModel
    {
        public List<SellerPaymentItemViewModel> Items { get; set; } = new();
        public int SalesCount { get; set; }
        public decimal TotalNet { get; set; }
    }
}
