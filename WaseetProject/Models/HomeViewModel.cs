using WaseetProject.BLL.ViewModels.PropertyViewModel;

namespace WaseetProject.Models
{
    // بيانات الصفحة الرئيسية: أحدث العقارات + القوائم + عدد العقارات المتاحة لكل نوع ومنطقة
    public sealed class HomeViewModel
    {
        public PropertyLookupsViewModel Lookups { get; set; } = new();
        public List<PropertyCardViewModel> Latest { get; set; } = new();
        public Dictionary<int, int> TypeCounts { get; set; } = new();
        public Dictionary<int, int> AreaCounts { get; set; } = new();
    }

    // صفحة "غير موجود" الودودة (Views/Shared/Missing.cshtml)
    public sealed record MissingPageViewModel(string Title, string Message);

    // بيانات التواصل مع المعلن (_ContactButtons)
    public sealed record ContactInfo(string? Phone, string? Whatsapp, string WhatsAppText);
}
