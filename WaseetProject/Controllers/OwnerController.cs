using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WaseetProject.BLL.Common;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.OwnerViewModel;
using WaseetProject.DAL.Entities.Enums;
using WaseetProject.Models;
using WaseetProject.Security;
using WaseetProject.Storage;

namespace WaseetProject.Controllers
{
    [Authorize(Policy = Policies.ListingsAccess)]
    public class OwnerController : BaseController
    {
        private const int MaxImages = 6;
        private const long MaxImageSize = 5 * 1024 * 1024;
        private const long MaxRequestSize = 36L * 1024 * 1024;
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };

        private readonly IOwnerService ownerService;
        private readonly IWebHostEnvironment env;
        private readonly IOfficeAccessService office;
        private readonly INotificationService notifications;

        public OwnerController(IOwnerService _ownerService, IWebHostEnvironment _env, IOfficeAccessService _office, INotificationService _notifications)
        {
            notifications = _notifications;
            ownerService = _ownerService;
            env = _env;
            office = _office;
        }

        private async Task<PropertyScope?> GetScopeAsync()
        {
            var result = await office.GetPropertyScopeAsync(CurrentUserId, HttpContext.RequestAborted);
            return result.Succeeded ? result.Value : null;
        }


        public async Task<IActionResult> Index(string? search, PropertyStatus? status)
        {
            var scope = await GetScopeAsync();
            if (scope is null || !scope.CanView) return Forbid();

            var properties = await ownerService.GetMyPropertiesAsync(scope.PublisherId, search, status, scope.AssignedAgentId);

            ViewData["CanAdd"] = scope.CanAdd;
            ViewData["CanEdit"] = scope.CanEdit;
            ViewData["CanDelete"] = scope.CanDelete;

            ViewBag.Search = search;
            ViewBag.Status = status;
            return View(properties);
        }


        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var scope = await GetScopeAsync();
            if (scope is null || !scope.CanAdd) return Forbid();

            await FillListsAsync();
            return View(new OwnerPropertyViewModel());
        }

        [HttpPost, RequestSizeLimit(MaxRequestSize)]
        public async Task<IActionResult> Create(OwnerPropertyViewModel model, List<IFormFile>? newImages)
        {
            var scope = await GetScopeAsync();
            if (scope is null || !scope.CanAdd) return Forbid();

            var files = NonEmpty(newImages);
            await ValidateFormAsync(model, files, 0);

            if (!ModelState.IsValid)
            {
                await FillListsAsync();
                return View(model);
            }

            var urls = await SaveImagesAsync(files);
           
            await ownerService.CreateAsync(scope.PublisherId, model, urls, scope.IsEmployee ? CurrentUserId : null);
            await notifications.NotifyAdminsAsync(NotificationTypes.ListingSubmitted,
                "إعلان جديد محتاج مراجعة", $"إعلان «{model.Title}» اتضاف ومستني الموافقة.", "/reviewprop/propview", HttpContext.RequestAborted);

            TempData["Success"] = "تم إرسال الإعلان للمراجعة. هيتنشر بعد موافقة الإدارة.";
            return RedirectToAction(nameof(Index));
        }

       

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var scope = await GetScopeAsync();
            if (scope is null || !scope.CanEdit) return Forbid();

            var property = await ownerService.GetMyPropertyAsync(scope.PublisherId, id, scope.AssignedAgentId);
            if (property == null)
                return MissingPage("العقار غير موجود", "الإعلان ده مش موجود أو مش بتاعك.");

            if (!StatusLabels.IsEditable(property.Status))
            {
                TempData["Error"] = "لا يمكن تعديل إعلان بعد بيعه أو تأجيره أو انتهائه.";
                return RedirectToAction(nameof(Index));
            }

            await FillListsAsync();
            ViewBag.ExistingImages = OrderedImages(property);
            return View(ownerService.ToViewModel(property));
        }

        [HttpPost, RequestSizeLimit(MaxRequestSize)]
        public async Task<IActionResult> Edit(int id, OwnerPropertyViewModel model, List<IFormFile>? newImages, List<int>? removedImageIds)
        {
            var scope = await GetScopeAsync();
            if (scope is null || !scope.CanEdit) return Forbid();

            var property = await ownerService.GetMyPropertyAsync(scope.PublisherId, id, scope.AssignedAgentId);
            if (property == null)
                return MissingPage("العقار غير موجود", "الإعلان ده مش موجود أو مش بتاعك.");

            if (!StatusLabels.IsEditable(property.Status))
            {
                TempData["Error"] = "لا يمكن تعديل إعلان بعد بيعه أو تأجيره أو انتهائه.";
                return RedirectToAction(nameof(Index));
            }

            model.Id = id;
            removedImageIds ??= new List<int>();
            var files = NonEmpty(newImages);

           
            var keptCount = property.propertyImages.Count(i => !removedImageIds.Contains(i.Id));
            await ValidateFormAsync(model, files, keptCount);

            if (!ModelState.IsValid)
            {
                await FillListsAsync();
                ViewBag.ExistingImages = OrderedImages(property);
                return View(model);
            }

           
            var removedUrls = property.propertyImages
                .Where(i => removedImageIds.Contains(i.Id))
                .Select(i => i.Url)
                .ToList();

            var urls = await SaveImagesAsync(files);
            await ownerService.UpdateAsync(property, model, removedImageIds, urls);
            await notifications.NotifyAdminsAsync(NotificationTypes.EditSubmitted,
                "تعديل إعلان محتاج مراجعة", $"إعلان «{model.Title}» اتعدّل ومستني مراجعة التعديلات.", "/Admin/Edits", HttpContext.RequestAborted);

            foreach (var url in removedUrls)
                DeleteImageFile(url);

            TempData["Success"] = "تم حفظ التعديلات. الإعلان رجع قيد المراجعة.";
            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var scope = await GetScopeAsync();
            if (scope is null || !scope.CanDelete) return Forbid();

            var property = await ownerService.GetMyPropertyAsync(scope.PublisherId, id, scope.AssignedAgentId);
            if (property == null)
                return MissingPage("العقار غير موجود", "الإعلان ده مش موجود أو مش بتاعك.");

            if (property.Status == PropertyStatus.Reserved)
            {
                TempData["Error"] = "لا يمكن حذف عقار تم شراؤه عبر وسيط. تواصل مع الإدارة.";
                return RedirectToAction(nameof(Index));
            }

            var urls = property.propertyImages.Select(i => i.Url).ToList();
            await ownerService.DeleteAsync(property);

            foreach (var url in urls)
                DeleteImageFile(url);

            TempData["Success"] = "تم حذف الإعلان.";
            return RedirectToAction(nameof(Index));
        }

       
        private async Task FillListsAsync()
        {
            ViewBag.TypeList = new SelectList(await ownerService.GetPropertyTypesAsync(), "Id", "Name");
            ViewBag.AreaList = new SelectList(await ownerService.GetAreasAsync(), "Id", "Name");
        }

        private static List<IFormFile> NonEmpty(List<IFormFile>? files)
        {
            return files?.Where(f => f.Length > 0).ToList() ?? new List<IFormFile>();
        }

        private static List<WaseetProject.DAL.Entities.PropertyImage> OrderedImages(WaseetProject.DAL.Entities.Property property)
        {
            return property.propertyImages
                .OrderByDescending(i => i.IsMain)
                .ThenBy(i => i.SortOrder)
                .ToList();
        }

       
        private async Task ValidateFormAsync(OwnerPropertyViewModel model, List<IFormFile> files, int keptImagesCount)
        {
            if (model.ListingType != ListingType.Rent)
            {
                model.RentPeriod = null;
                ModelState.Remove(nameof(model.RentPeriod));
            }

            if (model.ListingType == ListingType.Rent && model.RentPeriod == null)
                ModelState.AddModelError(nameof(model.RentPeriod), "فترة الإيجار مطلوبة");

            if (model.PropertyTypeId > 0 && !await ownerService.PropertyTypeExistsAsync(model.PropertyTypeId))
                ModelState.AddModelError(nameof(model.PropertyTypeId), "نوع الوحدة غير صحيح");

            if (model.AreaId > 0 && !await ownerService.AreaExistsAsync(model.AreaId))
                ModelState.AddModelError(nameof(model.AreaId), "المنطقة غير متاحة");

            if (keptImagesCount + files.Count == 0)
                ModelState.AddModelError("newImages", "لازم ترفع صورة واحدة على الأقل للعقار.");

            if (keptImagesCount + files.Count > MaxImages)
                ModelState.AddModelError("newImages", $"الحد الأقصى {MaxImages} صور للإعلان.");

            foreach (var file in files)
            {
                if (file.Length > MaxImageSize)
                {
                    ModelState.AddModelError("newImages", "حجم الصورة يجب ألا يزيد عن 5 ميجابايت.");
                    break;
                }

                var header = new byte[12];
                int read;
                await using (var probe = file.OpenReadStream())
                    read = await probe.ReadAsync(header.AsMemory(0, header.Length));

                if (read < header.Length || ImageFiles.DetectExtension(header) is null)
                {
                    ModelState.AddModelError("newImages", "الصور المسموحة: JPG أو PNG أو WEBP فقط (والملف لازم يكون صورة فعلًا).");
                    break;
                }
            }
        }

        
        private async Task<List<string>> SaveImagesAsync(List<IFormFile> files)
        {
            var urls = new List<string>();
            if (files.Count == 0) return urls;

            var folder = Path.Combine(env.WebRootPath, "uploads", "properties");
            Directory.CreateDirectory(folder);

            foreach (var file in files)
            {
               
                var header = new byte[12];
                await using (var probe = file.OpenReadStream())
                    await probe.ReadAsync(header.AsMemory(0, header.Length));
                var extension = ImageFiles.DetectExtension(header) ?? ".jpg";
                var fileName = $"{CurrentUserId}-{Guid.NewGuid():N}{extension}";

                using (var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                urls.Add("/uploads/properties/" + fileName);
            }

            return urls;
        }

        private void DeleteImageFile(string url)
        {
            const string prefix = "/uploads/properties/";
            if (!url.StartsWith(prefix)) return;

            var path = Path.Combine(env.WebRootPath, "uploads", "properties", Path.GetFileName(url));
            if (System.IO.File.Exists(path))
                System.IO.File.Delete(path);
        }
    }
}