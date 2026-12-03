using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.PropertyViewModel;
using WaseetProject.DAL.Repository.Interfaces;

namespace WaseetProject.BLL.Services.Classes
{
    public class LookupService : ILookupService
    {
        private readonly ILookupRepository lookups;

        public LookupService(ILookupRepository _lookups)
        {
            lookups = _lookups;
        }

        public async Task<PropertyLookupsViewModel> GetPropertyLookupsAsync(CancellationToken ct = default)
        {
            var categories = await lookups.GetCategoriesAsync(ct);
            var types = await lookups.GetPropertyTypesAsync(ct);
            var areas = await lookups.GetActiveAreasAsync(ct);

            return new PropertyLookupsViewModel
            {
                Categories = categories.Select(c => new LookupViewModel { Id = c.Id, Name = c.Name }).ToList(),
                PropertyTypes = types.Select(t => new PropertyTypeLookupViewModel { Id = t.Id, Name = t.Name, CategoryId = t.CategoryId, ImageUrl = t.ImageUrl }).ToList(),
                Areas = areas.Select(a => new LookupViewModel { Id = a.Id, Name = a.Name }).ToList(),
            };
        }
    }
}
