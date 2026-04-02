using ConsignmentCollector.Application.DTOs;
using ConsignmentCollector.Application.Exceptions;
using ConsignmentCollector.Application.Interfaces;
using ConsignmentCollector.Domain.Entities;
using ConsignmentCollector.Domain.Enums;
using ConsignmentCollector.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace ConsignmentCollector.Application.Services;

/// <summary>
/// Core business logic for managing consignment items.
/// All operations work against the local repository; sync is handled separately.
/// </summary>
public sealed class ConsignmentItemService
{
    private readonly IConsignmentItemRepository _repository;
    private readonly ILogger<ConsignmentItemService> _logger;

    public ConsignmentItemService(
        IConsignmentItemRepository repository,
        ILogger<ConsignmentItemService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<IReadOnlyList<ConsignmentItemDto>> GetAllAsync(CancellationToken ct = default)
    {
        _logger.LogDebug("Fetching all consignment items");
        var items = await _repository.GetAllAsync(ct);
        return items.Select(MapToDto).ToList();
    }

    public async Task<ConsignmentItemDto> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var item = await _repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(ConsignmentItem), id);
        return MapToDto(item);
    }

    public async Task<IReadOnlyList<ConsignmentItemDto>> SearchAsync(string query, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(query))
            throw new ValidationException(nameof(query), "Search query cannot be empty.");

        var items = await _repository.SearchAsync(query, ct);
        return items.Select(MapToDto).ToList();
    }

    public async Task<IReadOnlyList<ConsignmentItemDto>> GetByStoreAsync(string storeName, CancellationToken ct = default)
    {
        var items = await _repository.GetByStoreAsync(storeName, ct);
        return items.Select(MapToDto).ToList();
    }

    public async Task<ConsignmentItemDto> UpsertAsync(UpsertItemRequest request, CancellationToken ct = default)
    {
        Validate(request);

        if (request.Id is { } existingId)
        {
            var existing = await _repository.GetByIdAsync(existingId, ct)
                ?? throw new NotFoundException(nameof(ConsignmentItem), existingId);

            MapRequestToEntity(request, existing);
            existing.SyncState = SyncState.Updated;
            existing.UpdatedAt = DateTime.UtcNow;
            existing.Version++;

            await _repository.UpdateAsync(existing, ct);
            _logger.LogInformation("Updated item {Id}", existing.Id);
            return MapToDto(existing);
        }

        var newItem = new ConsignmentItem();
        MapRequestToEntity(request, newItem);
        newItem.SyncState = SyncState.Created;

        await _repository.AddAsync(newItem, ct);
        _logger.LogInformation("Created item {Id}", newItem.Id);
        return MapToDto(newItem);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var item = await _repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(ConsignmentItem), id);

        // Soft delete: mark for sync deletion
        item.SyncState = SyncState.Deleted;
        item.UpdatedAt = DateTime.UtcNow;
        await _repository.UpdateAsync(item, ct);
        _logger.LogInformation("Soft-deleted item {Id}", id);
    }

    public async Task MarkSoldAsync(Guid id, decimal salePrice, CancellationToken ct = default)
    {
        var item = await _repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(ConsignmentItem), id);

        item.Status = ItemStatus.Sold;
        item.SalePrice = salePrice;
        item.SoldDate = DateTime.UtcNow;
        item.SyncState = SyncState.Updated;
        item.UpdatedAt = DateTime.UtcNow;
        item.Version++;

        await _repository.UpdateAsync(item, ct);
        _logger.LogInformation("Marked item {Id} as sold at {Price}", id, salePrice);
    }

    // --- Private helpers ---

    private static void Validate(UpsertItemRequest request)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(request.Name))
            errors[nameof(request.Name)] = ["Name is required."];
        if (string.IsNullOrWhiteSpace(request.StoreName))
            errors[nameof(request.StoreName)] = ["Store name is required."];
        if (request.AskingPrice < 0)
            errors[nameof(request.AskingPrice)] = ["Asking price cannot be negative."];
        if (request.MinPrice < 0)
            errors[nameof(request.MinPrice)] = ["Minimum price cannot be negative."];
        if (request.MinPrice > request.AskingPrice && request.AskingPrice > 0)
            errors[nameof(request.MinPrice)] = ["Minimum price cannot exceed asking price."];

        if (errors.Count > 0)
            throw new ValidationException(errors);
    }

    private static void MapRequestToEntity(UpsertItemRequest r, ConsignmentItem e)
    {
        e.Name = r.Name.Trim();
        e.Description = r.Description?.Trim();
        e.Sku = r.Sku?.Trim();
        e.Category = r.Category?.Trim();
        e.Brand = r.Brand?.Trim();
        e.Condition = r.Condition?.Trim();
        e.AskingPrice = r.AskingPrice;
        e.MinPrice = r.MinPrice;
        e.Status = r.Status;
        e.StoreName = r.StoreName.Trim();
        e.StoreLocation = r.StoreLocation?.Trim();
        e.DateConsigned = r.DateConsigned;
        e.ExpirationDate = r.ExpirationDate;
        e.PhotoPaths = r.PhotoPaths;
        e.Notes = r.Notes?.Trim();
    }

    private static ConsignmentItemDto MapToDto(ConsignmentItem i) => new(
        i.Id, i.Name, i.Description, i.Sku, i.Category, i.Brand, i.Condition,
        i.AskingPrice, i.MinPrice, i.SalePrice, i.Status,
        i.StoreName, i.StoreLocation, i.DateConsigned, i.ExpirationDate,
        i.SoldDate, i.PhotoPaths, i.Notes, i.SyncState, i.UpdatedAt, i.CreatedAt);
}
