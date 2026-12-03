using Microsoft.AspNetCore.Mvc;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.PropertyViewModel;

namespace WaseetProject.Controllers
{
    // صفحات الباحث: تصفح وبحث العقارات + تفاصيل العقار
    public class PropertyController : BaseController
    {
        private readonly ISeekerService seekerService;
        private readonly ILookupService lookupService;

        public PropertyController(ISeekerService _seekerService, ILookupService _lookupService)
        {
            seekerService = _seekerService;
            lookupService = _lookupService;
        }

        // GET /Property?Search=..&ListingTypes=Sale&AreaIds=1&MinPrice=..&SortBy=..&Page=2
        // أسماء الـ query string = خصائص PropertyFilterViewModel فبيتعمل Bind مباشرة
        // type = اسم نوع العقار (من روابط الفوتر) وبيتحوّل لـ PropertyTypeIds
        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] PropertyFilterViewModel filter, string? type)
        {
            var lookups = await lookupService.GetPropertyLookupsAsync();

            if (!string.IsNullOrWhiteSpace(type))
            {
                var match = lookups.PropertyTypes.FirstOrDefault(t => t.Name == type.Trim());
                if (match != null && !filter.PropertyTypeIds.Contains(match.Id))
                    filter.PropertyTypeIds.Add(match.Id);
            }

            var model = await seekerService.SearchAsync(filter, CurrentUserIdOrNull);
            model.Lookups = lookups;
            return View(model);
        }

        // GET /Property/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var property = await seekerService.GetDetailsAsync(id, CurrentUserIdOrNull);
            if (property == null)
                return MissingPage("العقار غير موجود", "تحقّق من رابط العقار أو تصفح الإعلانات المتاحة.");

            return View(property);
        }
    }
}
