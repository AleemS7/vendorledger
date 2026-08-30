using Microsoft.AspNetCore.Diagnostics;
using VendorLedger.Common;

namespace VendorLedger.WebApi.Infrastructure;

/// <summary>
/// Terminal handler for unhandled exceptions: logs full detail server-side, returns a
/// 500 with a ProblemDetails-shaped <see cref="ApiError"/> inside the ApiResult envelope.
/// The client sees only the trace id — no exception internals (CONTRIBUTING.md security).
/// </summary>
public sealed partial class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        LogUnhandledException(logger, exception, httpContext.Request.Method, httpContext.Request.Path);

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

        var error = new ApiError(
            Title: "An unexpected error occurred.",
            Status: StatusCodes.Status500InternalServerError,
            Type: "https://tools.ietf.org/html/rfc9110#section-15.6.1",
            TraceId: httpContext.TraceIdentifier);

        await httpContext.Response.WriteAsJsonAsync(ApiResult.Fail<object>(error), cancellationToken);
        return true;
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Unhandled exception handling {Method} {Path}")]
    private static partial void LogUnhandledException(ILogger logger, Exception exception, string method, string path);
}
