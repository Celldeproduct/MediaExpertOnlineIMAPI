using MediaExpert.Api.Middleware;

namespace MediaExpert.Api.Extensions;

public static class MiddlewareExtensions
{
    /// <summary>Registers the global exception handler. Place this early in the pipeline.</summary>
    public static IApplicationBuilder UseGlobalExceptionHandling(this IApplicationBuilder app) =>
        app.UseMiddleware<GlobalExceptionMiddleware>();
}
