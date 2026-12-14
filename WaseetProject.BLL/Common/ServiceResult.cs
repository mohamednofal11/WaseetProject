namespace WaseetProject.BLL.Common
{
    public enum ServiceErrorKind
    {
        None = 0,
        Validation = 1,
        Unauthorized = 2,
        Forbidden = 3,
        NotFound = 4,
        Conflict = 5
    }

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
