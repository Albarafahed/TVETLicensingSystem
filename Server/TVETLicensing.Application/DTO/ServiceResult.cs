namespace TVETLicensing.Application.DTO;

public sealed class ServiceResult<T>
{
    public bool IsSuccess { get; init; }
    public T? Data { get; init; }
    public string? Error { get; init; }
    public int StatusCode { get; init; } = 200;

    public static ServiceResult<T> Ok(T data, int statusCode = 200) => new() { IsSuccess = true, Data = data, StatusCode = statusCode };
    public static ServiceResult<T> Fail(string error, int statusCode = 400) => new() { IsSuccess = false, Error = error, StatusCode = statusCode };
}
