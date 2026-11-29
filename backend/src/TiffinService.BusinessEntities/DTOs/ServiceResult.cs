namespace TiffinService.BusinessEntities.DTOs;

public enum ServiceStatusCode
{
    Ok = 200,
    BadRequest = 400,
    Unauthorized = 401,
    NotFound = 404
}

public record ServiceResult<T>(
    bool IsSuccess,
    ServiceStatusCode StatusCode,
    T? Data = default,
    string? ErrorMessage = null
)
{
    public static ServiceResult<T> Ok(T data) => new(true, ServiceStatusCode.Ok, data);
    public static ServiceResult<T> BadRequest(string message) => new(false, ServiceStatusCode.BadRequest, default, message);
    public static ServiceResult<T> Unauthorized(string message) => new(false, ServiceStatusCode.Unauthorized, default, message);
    public static ServiceResult<T> NotFound(string message = "Resource not found.") => new(false, ServiceStatusCode.NotFound, default, message);
}
