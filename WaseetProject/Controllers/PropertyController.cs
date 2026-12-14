using WaseetProject.DAL.Entities.Enums;
using Microsoft.AspNetCore.Mvc;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.PropertyViewModel;

namespace WaseetProject.Controllers
{
    public class PropertyController : BaseController
    {
        private readonly ISeekerService seekerService;
        private readonly ILookupService lookupService;

        public PropertyController(ISeekerService _seekerService, ILookupService _lookupService)
        {
            seekerService = _seekerService;
            lookupService = _lookupService;
        }

        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] PropertyFilterViewModel filter, string? type)
        {
            ModelState.Clear();
            NormalizeFilter(filter);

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

        private void NormalizeFilter(PropertyFilterViewModel filter)
        {
            var query = Request.Query;

            filter.Search = string.IsNullOrWhiteSpace(filter.Search) ? null : filter.Search.Trim();
            if (filter.Search is { Length: > 200 }) filter.Search = filter.Search[..200];

            filter.ListingTypes = ParseEnums<ListingType>(query["ListingTypes"]);
            filter.FinishingTypes = ParseEnums<FinishingType>(query["FinishingTypes"]);
            filter.RentPeriods = ParseEnums<RentPeriod>(query["RentPeriods"]);
            filter.CategoryIds = ParseIds(query["CategoryIds"]);
            filter.PropertyTypeIds = ParseIds(query["PropertyTypeIds"]);
            filter.AreaIds = ParseIds(query["AreaIds"]);
            filter.Bedrooms = ParseIds(query["Bedrooms"]);
            filter.Bathrooms = ParseIds(query["Bathrooms"]);

            filter.MinPrice = ParseNumber(query["MinPrice"]);
            filter.MaxPrice = ParseNumber(query["MaxPrice"]);
            filter.MinSize = ParseNumber(query["MinSize"]);
            filter.MaxSize = ParseNumber(query["MaxSize"]);
            if (filter.MinPrice > filter.MaxPrice) (filter.MinPrice, filter.MaxPrice) = (filter.MaxPrice, filter.MinPrice);
            if (filter.MinSize > filter.MaxSize) (filter.MinSize, filter.MaxSize) = (filter.MaxSize, filter.MinSize);

            var sort = ParseEnums<PropertySortBy>(query["SortBy"]);
            filter.SortBy = sort.Count > 0 ? sort[0] : PropertySortBy.Newest;

            var page = ParseIds(query["Page"]);
            filter.Page = page.Count > 0 ? page[0] : 1;
            filter.PageSize = 12;
        }

        private static List<TEnum> ParseEnums<TEnum>(Microsoft.Extensions.Primitives.StringValues values) where TEnum : struct, Enum
        {
            var result = new List<TEnum>();
            foreach (var raw in values)
            {
                var text = ToLatinDigits(raw)?.Trim();
                if (string.IsNullOrEmpty(text)) continue;
                if (Enum.TryParse<TEnum>(text, true, out var value) && Enum.IsDefined(value) && !result.Contains(value))
                    result.Add(value);
            }
            return result;
        }

        private static List<int> ParseIds(Microsoft.Extensions.Primitives.StringValues values)
        {
            var result = new List<int>();
            foreach (var raw in values)
            {
                var text = ToLatinDigits(raw)?.Trim();
                if (int.TryParse(text, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var id)
                    && id > 0 && !result.Contains(id))
                    result.Add(id);
            }
            return result;
        }

        private static decimal? ParseNumber(Microsoft.Extensions.Primitives.StringValues values)
        {
            var text = ToLatinDigits(values.FirstOrDefault())?.Replace(",", "").Replace("٬", "").Replace("٫", ".").Replace(" ", "").Trim();
            if (string.IsNullOrEmpty(text)) return null;
            return decimal.TryParse(text, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var value) && value >= 0
                ? value
                : null;
        }

        private static string? ToLatinDigits(string? value)
        {
            if (string.IsNullOrEmpty(value)) return value;
            var chars = value.ToCharArray();
            for (var i = 0; i < chars.Length; i++)
            {
                if (chars[i] >= '٠' && chars[i] <= '٩') chars[i] = (char)('0' + (chars[i] - '٠'));
                else if (chars[i] >= '۰' && chars[i] <= '۹') chars[i] = (char)('0' + (chars[i] - '۰'));
            }
            return new string(chars);
        }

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
