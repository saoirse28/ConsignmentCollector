namespace ConsignmentCollector.Domain.Enums;

/// <summary>
/// Sync state for offline-first conflict resolution.
/// </summary>
public enum SyncState
{
    Synced = 0,
    Created = 1,
    Updated = 2,
    Deleted = 3
}
