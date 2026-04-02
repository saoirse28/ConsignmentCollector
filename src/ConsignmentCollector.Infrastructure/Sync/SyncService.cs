using ConsignmentCollector.Application.Interfaces;
using ConsignmentCollector.Domain.Entities;
using ConsignmentCollector.Domain.Enums;
using ConsignmentCollector.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace ConsignmentCollector.Infrastructure.Sync;

/// <summary>
/// Offline-first sync engine.
///
/// Strategy:
/// - Every mutation sets SyncState to Created/Updated/Deleted and bumps UpdatedAt.
/// - On connectivity, push pending changes to remote (pluggable endpoint).
/// - Pull remote changes and apply with last-write-wins conflict resolution.
/// - This implementation uses a file-based queue as a stand-in for a remote API.
///   Replace <see cref="PushBatchAsync"/> / <see cref="PullBatchAsync"/> with real
///   HTTP calls when a backend is available.
/// </summary>
public sealed class SyncService : ISyncService
{
    private readonly IConsignmentItemRepository _itemRepo;
    private readonly IConnectivityService _connectivity;
    private readonly ILogger<SyncService> _logger;

    // File-based staging area (replace with real API later)
    private readonly string _stagingDir;

    public SyncService(
        IConsignmentItemRepository itemRepo,
        IConnectivityService connectivity,
        ILogger<SyncService> logger)
    {
        _itemRepo = itemRepo;
        _connectivity = connectivity;
        _logger = logger;
        _stagingDir = Path.Combine(FileSystem.AppDataDirectory, "sync_staging");
        Directory.CreateDirectory(_stagingDir);
    }

    public async Task<SyncResult> SyncAsync(CancellationToken ct = default)
    {
        if (!_connectivity.IsConnected)
        {
            _logger.LogDebug("Sync skipped — offline");
            return new SyncResult(false, 0, 0, 0, "No internet connection");
        }

        _logger.LogInformation("Starting sync...");
        var pushed = 0;
        var pulled = 0;
        var conflicts = 0;

        try
        {
            // 1. Push local changes
            var pending = await _itemRepo.GetPendingSyncAsync(ct);
            foreach (var item in pending)
            {
                await PushItemAsync(item, ct);
                item.SyncState = SyncState.Synced;
                await _itemRepo.UpdateAsync(item, ct);
                pushed++;
            }

            // 2. Pull remote changes
            var remoteItems = await PullBatchAsync(ct);
            foreach (var remote in remoteItems)
            {
                var local = await _itemRepo.GetByIdAsync(remote.Id, ct);
                if (local is null)
                {
                    // New from remote
                    remote.SyncState = SyncState.Synced;
                    await _itemRepo.AddAsync(remote, ct);
                    pulled++;
                }
                else if (local.SyncState == SyncState.Synced)
                {
                    // No local conflict — apply remote
                    CopyRemoteFields(remote, local);
                    local.SyncState = SyncState.Synced;
                    await _itemRepo.UpdateAsync(local, ct);
                    pulled++;
                }
                else if (remote.UpdatedAt > local.UpdatedAt)
                {
                    // Conflict: remote wins (last-write-wins)
                    _logger.LogWarning("Conflict for item {Id}: remote wins", remote.Id);
                    CopyRemoteFields(remote, local);
                    local.SyncState = SyncState.Synced;
                    await _itemRepo.UpdateAsync(local, ct);
                    conflicts++;
                }
                else
                {
                    // Local is newer or same — keep local, will push next cycle
                    _logger.LogDebug("Conflict for item {Id}: local wins", local.Id);
                }
            }

            _logger.LogInformation("Sync complete: pushed={Pushed}, pulled={Pulled}, conflicts={Conflicts}",
                pushed, pulled, conflicts);
            return new SyncResult(true, pushed, pulled, conflicts);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Sync failed");
            return new SyncResult(false, pushed, pulled, conflicts, ex.Message);
        }
    }

    public async Task<int> GetPendingChangesCountAsync(CancellationToken ct = default)
    {
        var pending = await _itemRepo.GetPendingSyncAsync(ct);
        return pending.Count;
    }

    // --- Pluggable remote operations ---
    // Replace these with real HTTP calls to your backend.

    private async Task PushItemAsync(ConsignmentItem item, CancellationToken ct)
    {
        // Write to staging file as JSON (simulates remote push)
        var path = Path.Combine(_stagingDir, $"{item.Id}.json");
        var json = System.Text.Json.JsonSerializer.Serialize(item);
        await File.WriteAllTextAsync(path, json, ct);
        _logger.LogDebug("Pushed item {Id} to staging", item.Id);
    }

    private async Task<List<ConsignmentItem>> PullBatchAsync(CancellationToken ct)
    {
        // Read staging files as "remote" data
        var items = new List<ConsignmentItem>();
        foreach (var file in Directory.GetFiles(_stagingDir, "*.json"))
        {
            try
            {
                var json = await File.ReadAllTextAsync(file, ct);
                var item = System.Text.Json.JsonSerializer.Deserialize<ConsignmentItem>(json);
                if (item is not null)
                    items.Add(item);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to read staging file {File}", file);
            }
        }
        return items;
    }

    private static void CopyRemoteFields(ConsignmentItem source, ConsignmentItem target)
    {
        target.Name = source.Name;
        target.Description = source.Description;
        target.Sku = source.Sku;
        target.Category = source.Category;
        target.Brand = source.Brand;
        target.Condition = source.Condition;
        target.AskingPrice = source.AskingPrice;
        target.MinPrice = source.MinPrice;
        target.SalePrice = source.SalePrice;
        target.Status = source.Status;
        target.StoreName = source.StoreName;
        target.StoreLocation = source.StoreLocation;
        target.DateConsigned = source.DateConsigned;
        target.ExpirationDate = source.ExpirationDate;
        target.SoldDate = source.SoldDate;
        target.PhotoPaths = source.PhotoPaths;
        target.Notes = source.Notes;
        target.UpdatedAt = source.UpdatedAt;
        target.Version = source.Version;
    }
}
