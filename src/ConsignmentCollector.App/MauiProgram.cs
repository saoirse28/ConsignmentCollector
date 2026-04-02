using ConsignmentCollector.App.Services;
using ConsignmentCollector.App.ViewModels;
using ConsignmentCollector.App.Pages;
using ConsignmentCollector.Infrastructure;
using ConsignmentCollector.Infrastructure.Data;
using ConsignmentCollector.Infrastructure.Logging;
using Microsoft.Extensions.Logging;

namespace ConsignmentCollector.App;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        // 1. Configure Serilog
        var logDir = Path.Combine(FileSystem.AppDataDirectory, "logs");
        SerilogConfigurator.Configure(logDir);

        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // 2. Database
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "consignment.db");

        // Fire-and-forget DB init (runs once on first launch)
        Task.Run(() => DatabaseInitializer.InitializeAsync(dbPath)).GetAwaiter().GetResult();

        // 3. Infrastructure DI (repos, sync, Serilog logging)
        builder.Services.AddInfrastructure(dbPath);

        // 4. Platform services
        builder.Services.AddSingleton<IBiometricService, BiometricService>();
        builder.Services.AddSingleton<IConnectivityService, ConnectivityService>();

        // 5. ViewModels
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<ItemListViewModel>();
        builder.Services.AddTransient<ItemDetailViewModel>();
        builder.Services.AddTransient<ItemEditViewModel>();

        // 6. Pages
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<ItemListPage>();
        builder.Services.AddTransient<ItemDetailPage>();
        builder.Services.AddTransient<ItemEditPage>();

        return builder.Build();
    }
}
