namespace API1.Services
{
    public enum ServiceStatus
    {
        Success,
        NotFound,
        Conflict,
        Unauthorized,
        Forbidden
    }

    public class ServiceResult
    {
        public ServiceStatus Status { get; protected init; }

        public string? Error { get; protected init; }

        public bool IsSuccess => Status == ServiceStatus.Success;

        public static ServiceResult Success() => new() { Status = ServiceStatus.Success };

        public static ServiceResult NotFound(string error) => new() { Status = ServiceStatus.NotFound, Error = error };

        public static ServiceResult Conflict(string error) => new() { Status = ServiceStatus.Conflict, Error = error };

        public static ServiceResult Unauthorized(string error) => new() { Status = ServiceStatus.Unauthorized, Error = error };

        public static ServiceResult Forbidden(string error) => new() { Status = ServiceStatus.Forbidden, Error = error };
    }

    public class ServiceResult<T> : ServiceResult
    {
        public T? Value { get; private init; }

        public static ServiceResult<T> Success(T value) => new() { Status = ServiceStatus.Success, Value = value };

        public static ServiceResult<T> From(ServiceResult error) => new() { Status = error.Status, Error = error.Error };
    }
}
