using ConsignmentCollector.Domain.Entities;

namespace ConsignmentCollector.Application.Interfaces;

/// <summary>
/// Sync engine contract — pushes local changes and pulls remote updates.
/// </summary>
public interface ISyncService
{
    Task<SyncResult> SyncAsync(CancellationToken ct = default);
    Task<int> GetPendingChangesCountAsync(CancellationToken ct = default);
}

public sealed record SyncResult(
    bool Success,
    int Pushed,
    int Pulled,
    int Conflicts,
    string? ErrorMessage = null);
