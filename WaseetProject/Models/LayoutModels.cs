using System.Security.Claims;
using WaseetProject.BLL.ViewModels.PropertyViewModel;
using WaseetProject.Extensions;
using WaseetProject.Security;

namespace WaseetProject.Models
{
    // عنصر في مسار التنقل (_AdminBreadcrumbs)
    public sealed record BreadcrumbItem(string Label, string? Href = null);

    // بيانات صندوق المستخدم في الهيدر (الاسم + نوع الحساب + الصورة)، من الـ Claims من غير أي Query
    public sealed record UserSummary(string Name, string RoleLabel, string? AvatarUrl)
    {
        public string Initial => string.IsNullOrWhiteSpace(Name) ? "؟" : Name.Trim()[..1];

        public static UserSummary From(ClaimsPrincipal user) =>
            new(user.GetFullName() ?? "", SiteRoutes.RoleLabel(user.GetRole()), user.GetAvatarUrl());
    }

    // موديل _PropertyFilters: الفلاتر الحالية (من الـ query string) + القوائم
    public sealed class PropertyFiltersViewModel
    {
        public PropertyFilterViewModel Filter { get; set; } = new();
        public PropertyLookupsViewModel Lookups { get; set; } = new();

        // لاحقة للـ ids لما الفورم يتعرض مرتين في نفس الصفحة (ديسكتوب + نافذة الموبايل)
        public string IdSuffix { get; set; } = "";

        // صفحة النتايج اللي الفورم (GET) بيبعت لها
        public string? Action { get; set; }

        // اختياري: عدد النتايج الحالي بيظهر تحت الفلاتر
        public int? ResultCount { get; set; }
    }
}
