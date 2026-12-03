using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.Models;

namespace WaseetProject.Controllers
{
    public class HomeController : BaseController
    {
        private const int LatestCount = 6;

        private readonly ISeekerService seekerService;
        private readonly ILookupService lookupService;

        public HomeController(ISeekerService _seekerService, ILookupService _lookupService)
        {
            seekerService = _seekerService;
            lookupService = _lookupService;
        }

        public async Task<IActionResult> Index()
        {
            var model = new HomeViewModel
            {
                Lookups = await lookupService.GetPropertyLookupsAsync(),
                Latest = await seekerService.GetLatestAsync(LatestCount, CurrentUserIdOrNull),
                TypeCounts = await seekerService.CountByTypeAsync(),
                AreaCounts = await seekerService.CountByAreaAsync(),
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
