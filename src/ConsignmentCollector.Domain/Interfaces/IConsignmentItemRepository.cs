using ConsignmentCollector.Domain.Entities;

namespace ConsignmentCollector.Domain.Interfaces;

/// <summary>
/// Repository abstraction for consignment items.
/// All queries operate on the local SQLite store.
/// </summary>
public interface IConsignmentItemRepository
{
    Task<ConsignmentItem?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<ConsignmentItem>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<ConsignmentItem>> SearchAsync(string query, CancellationToken ct = default);
    Task<IReadOnlyList<ConsignmentItem>> GetByStoreAsync(string storeName, CancellationToken ct = default);
    Task<IReadOnlyList<ConsignmentItem>> GetByStatusAsync(Enums.ItemStatus status, CancellationToken ct = default);
    Task AddAsync(ConsignmentItem item, CancellationToken ct = default);
    Task UpdateAsync(ConsignmentItem item, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<ConsignmentItem>> GetPendingSyncAsync(CancellationToken ct = default);
}
