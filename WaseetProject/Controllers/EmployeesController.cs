using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WaseetProject.BLL.Common;
using WaseetProject.BLL.Services.Interfaces;
using WaseetProject.BLL.ViewModels.EmployeeViewModel;
using WaseetProject.Extensions;
using WaseetProject.Security;

namespace WaseetProject.Controllers
{
    // موظفو المكتب: القائمة / دعوة موظف / الصلاحيات / الإيقاف والتفعيل / إسناد العقارات (حساب المكتب بس)
    [Authorize(Policy = Policies.AgencyOnly)]
    public class EmployeesController : BaseController
    {
        private readonly IEmployeeService employees;

        public EmployeesController(IEmployeeService _employees)
        {
            employees = _employees;
        }

        // القائمة

        [HttpGet]
        public async Task<IActionResult> Index(string? search, CancellationToken ct)
        {
            var result = await employees.GetEmployeesAsync(CurrentUserId, search, ct);
            if (!result.Succeeded) return OfficeRequired(result) ?? FailureResult(result);
            return View(result.Value);
        }

        // دعوة موظف (من غير بريد: بنعمل الحساب بكلمة مرور مؤقتة)

        [HttpGet]
        public IActionResult Create() => View(new InviteEmployeeViewModel());

        [HttpPost]
        public async Task<IActionResult> Create(InviteEmployeeViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await employees.InviteAsync(CurrentUserId, model, ct);
            if (!result.Succeeded)
            {
                var redirect = OfficeRequired(result);
                if (redirect is not null) return redirect;
                if (result.Kind != ServiceErrorKind.Conflict && result.Kind != ServiceErrorKind.Validation)
                    return FailureResult(result);

                // البريد المكرر يظهر تحت حقل البريد، وباقي الأخطاء في الأعلى
                ModelState.AddServiceError(result, result.Kind == ServiceErrorKind.Conflict ? nameof(InviteEmployeeViewModel.Email) : "");
                return View(model);
            }

            TempData["Success"] = "تم إنشاء حساب الموظف. سلّمه البريد وكلمة المرور المؤقتة، وهيغيّرها بعد أول دخول.";
            return RedirectToAction(nameof(Index));
        }

        // الصلاحيات

        [HttpGet]
        public async Task<IActionResult> Permissions(int id, CancellationToken ct)
        {
            var result = await employees.GetPermissionsAsync(CurrentUserId, id, ct);
            if (!result.Succeeded) return OfficeRequired(result) ?? MissingOrFail(result);
            return View(result.Value);
        }

        [HttpPost]
        public async Task<IActionResult> Permissions(EditEmployeePermissionsViewModel model, CancellationToken ct)
        {
            var result = await employees.UpdatePermissionsAsync(CurrentUserId, model, ct);
            if (!result.Succeeded) return OfficeRequired(result) ?? MissingOrFail(result);

            TempData["Success"] = "تم حفظ صلاحيات الموظف.";
            return RedirectToAction(nameof(Index));
        }

        // الإيقاف والتفعيل (عضوية الموظف في المكتب)

        [HttpPost]
        public async Task<IActionResult> SetActive(int id, bool active, CancellationToken ct)
        {
            var result = await employees.SetActiveAsync(CurrentUserId, id, active, ct);
            if (!result.Succeeded) return OfficeRequired(result) ?? MissingOrFail(result);

            TempData["Success"] = active ? "تم تفعيل الموظف." : "تم إيقاف الموظف، وراجعت عقاراته المسندة للمكتب.";
            return RedirectToAction(nameof(Index));
        }

        // إسناد العقارات وإعادة الإسناد

        [HttpGet]
        public async Task<IActionResult> Assignments(int? employeeId, bool unassigned, CancellationToken ct)
        {
            var result = await employees.GetAssignmentsAsync(CurrentUserId, employeeId, unassigned, ct);
            if (!result.Succeeded) return OfficeRequired(result) ?? FailureResult(result);
            return View(result.Value);
        }

        // employeeId فاضي = رجّع العقار للمكتب. filterEmployeeId / filterUnassigned بس عشان نرجع لنفس الفلتر بعد الحفظ.
        [HttpPost]
        public async Task<IActionResult> Assign(int propertyId, int? employeeId, int? filterEmployeeId, bool filterUnassigned, CancellationToken ct)
        {
            var result = await employees.AssignPropertyAsync(CurrentUserId, propertyId, employeeId, ct);
            if (!result.Succeeded)
            {
                var redirect = OfficeRequired(result);
                if (redirect is not null) return redirect;
                if (result.Kind != ServiceErrorKind.Validation && result.Kind != ServiceErrorKind.NotFound)
                    return FailureResult(result);

                TempData["Error"] = result.Error;
            }
            else
            {
                TempData["Success"] = employeeId.HasValue ? "تم إسناد العقار للموظف." : "تم إرجاع العقار للمكتب.";
            }

            return RedirectToAction(nameof(Assignments), new { employeeId = filterEmployeeId, unassigned = filterUnassigned });
        }

        // helpers

        // المكتب لسه ماعملش بياناته: نوديه لصفحة بيانات المكتب مع رسالة
        private IActionResult? OfficeRequired(ServiceResult result)
        {
            if (result.Succeeded || result.Error != EmployeeErrors.OfficeRequired) return null;

            TempData["Error"] = result.Error;
            return RedirectToAction("Edit", "Company");
        }

        // موظف مش موجود (أو من مكتب تاني): صفحة 404 ودودة، وغير كده الرد المناسب
        private IActionResult MissingOrFail(ServiceResult result)
        {
            return result.Kind == ServiceErrorKind.NotFound
                ? MissingPage("الموظف غير موجود", "الموظف ده مش موجود في مكتبك.")
                : FailureResult(result);
        }
    }
}
