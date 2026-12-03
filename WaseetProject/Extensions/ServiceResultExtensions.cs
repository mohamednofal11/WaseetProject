using WaseetProject.BLL.Common;

namespace WaseetProject.Extensions
{
    public static class ServiceResultExtensions
    {
        // نوع الخطأ في الـ Service → HTTP status code
        public static int ToStatusCode(this ServiceResult result)
        {
            if (result.Succeeded) return StatusCodes.Status200OK;

            return result.Kind switch
            {
                ServiceErrorKind.Validation => StatusCodes.Status400BadRequest,
                ServiceErrorKind.Unauthorized => StatusCodes.Status401Unauthorized,
                ServiceErrorKind.Forbidden => StatusCodes.Status403Forbidden,
                ServiceErrorKind.NotFound => StatusCodes.Status404NotFound,
                ServiceErrorKind.Conflict => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status500InternalServerError,
            };
        }
    }
}
