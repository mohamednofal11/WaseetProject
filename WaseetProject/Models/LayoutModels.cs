using System.Security.Claims;
using WaseetProject.BLL.ViewModels.PropertyViewModel;
using WaseetProject.Extensions;
using WaseetProject.Security;

namespace WaseetProject.Models
{
    public sealed record BreadcrumbItem(string Label, string? Href = null);

    public sealed record UserSummary(string Name, string RoleLabel, string? AvatarUrl)
    {
        public string Initial => string.IsNullOrWhiteSpace(Name) ? "؟" : Name.Trim()[..1];

        public static UserSummary From(ClaimsPrincipal user) =>
            new(user.GetFullName() ?? "", SiteRoutes.RoleLabel(user.GetRole()), user.GetAvatarUrl());
    }

    public sealed class PropertyFiltersViewModel
    {
        public PropertyFilterViewModel Filter { get; set; } = new();
        public PropertyLookupsViewModel Lookups { get; set; } = new();

        public string IdSuffix { get; set; } = "";

        public string? Action { get; set; }

        public int? ResultCount { get; set; }
    }
}
