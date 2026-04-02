using ConsignmentCollector.Domain.Entities;

namespace ConsignmentCollector.Domain.Interfaces;

public interface IStoreRepository
{
    Task<Store?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Store>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(Store store, CancellationToken ct = default);
    Task UpdateAsync(Store store, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
