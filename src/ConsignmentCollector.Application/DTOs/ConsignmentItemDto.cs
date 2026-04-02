using ConsignmentCollector.Domain.Enums;

namespace ConsignmentCollector.Application.DTOs;

public sealed record ConsignmentItemDto(
    Guid Id,
    string Name,
    string? Description,
    string? Sku,
    string? Category,
    string? Brand,
    string? Condition,
    decimal AskingPrice,
    decimal MinPrice,
    decimal? SalePrice,
    ItemStatus Status,
    string StoreName,
    string? StoreLocation,
    DateTime DateConsigned,
    DateTime? ExpirationDate,
    DateTime? SoldDate,
    string? PhotoPaths,
    string? Notes,
    SyncState SyncState,
    DateTime UpdatedAt,
    DateTime CreatedAt);
