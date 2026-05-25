using Microsoft.Extensions.Logging;

namespace MediaExpert.Infrastructure.Logging;

/// <summary>
/// Central place to configure logging providers. Kept provider-agnostic so a richer
/// sink (Serilog, OpenTelemetry, etc.) can be slotted in here without touching Program.cs.
/// </summary>
public static class LoggingExtensions
{
    public static ILoggingBuilder AddApplicationLogging(this ILoggingBuilder builder)
    {
        builder.ClearProviders();
        builder.AddSimpleConsole(options =>
        {
            options.SingleLine = true;
            options.TimestampFormat = "yyyy-MM-dd HH:mm:ss ";
        });
        builder.AddDebug();

        return builder;
    }
}
