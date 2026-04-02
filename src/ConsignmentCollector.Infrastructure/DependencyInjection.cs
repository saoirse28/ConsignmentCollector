using ConsignmentCollector.Application.Interfaces;
using ConsignmentCollector.Application.Services;
using ConsignmentCollector.Domain.Interfaces;
using ConsignmentCollector.Infrastructure.Data;
using ConsignmentCollector.Infrastructure.Sync;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;

namespace ConsignmentCollector.Infrastructure;

/// <summary>
/// DI registration for all infrastructure services.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string dbPath)
    {
        // Database
        services.AddSingleton<IConsignmentItemRepository>(
            sp => new ConsignmentItemRepository(dbPath, sp.GetRequiredService<ILogger<ConsignmentItemRepository>>()));
        services.AddSingleton<IStoreRepository>(
            sp => new StoreRepository(dbPath, sp.GetRequiredService<ILogger<StoreRepository>>()));

        // Sync
        services.AddSingleton<ISyncService, SyncService>();

        // Application services
        services.AddSingleton<ConsignmentItemService>();

        // Serilog
        services.AddLogging(builder =>
        {
            builder.ClearProviders();
            builder.AddSerilog(dispose: false);
        });

        return services;
    }
}
