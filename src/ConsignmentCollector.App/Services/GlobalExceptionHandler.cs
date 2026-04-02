using Microsoft.Extensions.Logging;

namespace ConsignmentCollector.App.Services;

/// <summary>
/// Global exception handler — catches unhandled exceptions from all contexts,
/// logs them via Serilog, and shows a user-friendly error page instead of crashing.
/// </summary>
public static class GlobalExceptionHandler
{
    private static ILogger? _logger;

    public static void Initialize(ILogger logger)
    {
        _logger = logger;

        // .NET unhandled exceptions
        AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;

        // Task (async) exceptions
        TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;

        // MAUI-specific exceptions
        Microsoft.Maui.Controls.Application.Current!.Dispatcher.Dispatch(() =>
        {
            // MAUI main thread errors are caught by AppDomain handler
        });
    }

    private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        var ex = e.ExceptionObject as Exception;
        _logger?.LogCritical(ex, "Unhandled exception — IsTerminating: {IsTerminating}", e.IsTerminating);

        if (ex is not null)
            ShowErrorToUser(ex);
    }

    private static void OnUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
    {
        _logger?.LogCritical(e.Exception, "Unobserved task exception");
        e.SetObserved(); // Prevent process termination

        ShowErrorToUser(e.Exception);
    }

    private static void ShowErrorToUser(Exception ex)
    {
        try
        {
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                var page = Application.Current?.Windows[0].Page;
                if (page is not null)
                {
                    var message = ex switch
                    {
                        Application.Exceptions.NotFoundException =>
                            ex.Message,
                        Application.Exceptions.ValidationException ve =>
                            string.Join("\n", ve.Errors.SelectMany(e => e.Value.Select(v => $"• {e.Key}: {v}"))),
                        _ => "An unexpected error occurred. The issue has been logged."
                    };

                    await page.DisplayAlert("Error", message, "OK");
                }
            });
        }
        catch
        {
            // If we can't show UI, just log — nothing else to do
        }
    }
}
