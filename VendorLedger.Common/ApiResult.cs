namespace VendorLedger.Common;

/// <summary>
/// Standard response envelope for every API response (CONTRIBUTING.md).
/// Exactly one of <see cref="Data"/> / <see cref="Error"/> is populated.
/// </summary>
public sealed record ApiResult<T>
{
    public bool Success { get; init; }

    public T? Data { get; init; }

    public ApiError? Error { get; init; }
}

/// <summary>
/// Factory methods live on a non-generic type so callers get type inference
/// (<c>ApiResult.Ok(dto)</c>) and the generic type carries no static state.
/// </summary>
public static class ApiResult
{
    public static ApiResult<T> Ok<T>(T data) => new() { Success = true, Data = data };

    public static ApiResult<T> Fail<T>(ApiError error) => new() { Success = false, Error = error };
}

/// <summary>
/// ProblemDetails-shaped error carried inside the envelope. Defined here rather than
/// reusing ASP.NET's ProblemDetails so Common stays framework-free (dependencies point
/// inward, CONTRIBUTING.md).
/// </summary>
public sealed record ApiError(
    string Title,
    int Status,
    string? Detail = null,
    string? Type = null,
    string? TraceId = null);
