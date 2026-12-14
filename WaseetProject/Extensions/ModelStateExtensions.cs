using Microsoft.AspNetCore.Mvc.ModelBinding;
using WaseetProject.BLL.Common;

namespace WaseetProject.Extensions
{
    public static class ModelStateExtensions
    {
        public static void AddServiceError(this ModelStateDictionary modelState, ServiceResult result, string key = "")
        {
            if (result.Succeeded) return;
            modelState.AddModelError(key, result.Error ?? "حدث خطأ غير متوقع. حاول مرة أخرى.");
        }
    }
}
