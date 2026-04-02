using Serilog;
using Serilog.Events;

namespace ConsignmentCollector.Infrastructure.Logging;

/// <summary>
/// Serilog configuration for the application.
/// Writes structured logs to rolling files in the app data directory.
/// </summary>
public static class SerilogConfigurator
{
    public static void Configure(string logDirectory)
    {
        Directory.CreateDirectory(logDirectory);

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .MinimumLevel.Override("Microsoft.Maui", LogEventLevel.Information)
            .Enrich.FromLogContext()
            .Enrich.WithProperty("App", "ConsignmentCollector")
            .WriteTo.File(
                path: Path.Combine(logDirectory, "app-.log"),
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 14,
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {SourceContext}: {Message:lj}{NewLine}{Exception}")
            .WriteTo.File(
                path: Path.Combine(logDirectory, "errors-.log"),
                restrictedToMinimumLevel: LogEventLevel.Error,
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 30)
            .CreateLogger();
    }

    public static void CloseAndFlush() => Log.CloseAndFlush();
}
