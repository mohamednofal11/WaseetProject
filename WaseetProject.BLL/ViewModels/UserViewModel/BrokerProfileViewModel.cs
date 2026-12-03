using System.ComponentModel.DataAnnotations;
using WaseetProject.BLL.ViewModels.CompanyViewModel;

namespace WaseetProject.BLL.ViewModels.UserViewModel
{
    // null = سمسار مستقل
    public class BrokerProfileViewModel
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string? Whatsapp { get; set; }
        public string? Bio { get; set; }
        public bool IsApproved { get; set; }
        public CompanyDetailsViewModel? Company { get; set; }
    }

    public class EditBrokerProfileViewModel
    {
        [MaxLength(20, ErrorMessage = "رقم الواتساب لا يزيد عن 20 حرف")]
        [RegularExpression(@"^(01[0125]\d{8}|\+?201[0125]\d{8})$", ErrorMessage = "أدخل رقم واتساب مصري صحيحًا")]
        public string? Whatsapp { get; set; }

        [MaxLength(1000, ErrorMessage = "النبذة لا تزيد عن 1000 حرف")]
        public string? Bio { get; set; }

        // null = سمسار مستقل
        [Range(1, int.MaxValue, ErrorMessage = "اختر المكتب")]
        public int? CompanyId { get; set; }
    }
}
