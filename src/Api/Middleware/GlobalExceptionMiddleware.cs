using System.Net;
using System.Text.Json;
using MediaExpert.Shared.Exceptions;
using MediaExpert.Shared.Responses;

namespace MediaExpert.Api.Middleware;

/// <summary>
/// Catches unhandled exceptions, logs them, and writes a consistent
/// <see cref="ApiResponse{T}"/> error envelope. Known <see cref="AppException"/>s map to
/// their declared status code; everything else becomes a 500 without leaking internals.
/// </summary>
public sealed class GlobalExceptionMiddleware
{
    // Match the documented envelope casing (Success / ErrorMessage), not camelCase.
    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web) { PropertyNamingPolicy = null };

    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var statusCode = exception is AppException appException
            ? appException.StatusCode
            : HttpStatusCode.InternalServerError;

        if (statusCode == HttpStatusCode.InternalServerError)
        {
            _logger.LogError(exception, "Unhandled exception processing {Path}", context.Request.Path);
        }
        else
        {
            _logger.LogWarning(exception, "Handled {StatusCode} on {Path}", (int)statusCode, context.Request.Path);
        }

        string message;
        if (exception is AppException)
        {
            message = exception.Message;
        }
        else
        {
            // Surface stack details only outside production to aid local debugging.
            message = _environment.IsDevelopment()
                ? exception.ToString()
                : "An unexpected error occurred.";
        }

        var response = ApiResponse<object>.Fail(message);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        await context.Response.WriteAsync(JsonSerializer.Serialize(response, JsonOptions));
    }
}
