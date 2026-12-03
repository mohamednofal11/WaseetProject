namespace WaseetProject.BLL.Common
{
    public enum ServiceErrorKind
    {
        None = 0,
        Validation = 1,    // بيانات غلط أو قاعدة عمل مش متحققة -> 400
        Unauthorized = 2,  // بيانات دخول غلط / مش مسجّل -> 401
        Forbidden = 3,     // مسجّل بس مش مسموحله -> 403
        NotFound = 4,      // مش موجود (أو مش متاح للعامة) -> 404
        Conflict = 5       // تعارض (بريد مكرر / حالة اتغيرت) -> 409
    }

    // نتيجة أي عملية في الـ Services، والـ Controller بيحوّلها لـ ModelState أو status code
    // الرسائل بالعربي وجاهزة تتعرض
    public class ServiceResult
    {
        public bool Succeeded { get; protected set; }
        public string? Error { get; protected set; }
        public ServiceErrorKind Kind { get; protected set; }

        public static ServiceResult Ok() => new() { Succeeded = true };
        public static ServiceResult Fail(ServiceErrorKind kind, string error) => new() { Succeeded = false, Kind = kind, Error = error };
    }

    public class ServiceResult<T> : ServiceResult
    {
        public T? Value { get; private set; }

        public static ServiceResult<T> Ok(T value) => new() { Succeeded = true, Value = value };
        public new static ServiceResult<T> Fail(ServiceErrorKind kind, string error) => new() { Succeeded = false, Kind = kind, Error = error };
    }
}
