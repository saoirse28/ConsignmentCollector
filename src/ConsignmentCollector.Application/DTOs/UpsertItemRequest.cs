using ConsignmentCollector.Domain.Enums;

namespace ConsignmentCollector.Application.DTOs;

/// <summary>
/// Create/update request for a consignment item.
/// </summary>
public sealed class UpsertItemRequest
{
    public Guid? Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Sku { get; set; }
    public string? Category { get; set; }
    public string? Brand { get; set; }
    public string? Condition { get; set; }
    public decimal AskingPrice { get; set; }
    public decimal MinPrice { get; set; }
    public ItemStatus Status { get; set; } = ItemStatus.Draft;
    public string StoreName { get; set; } = string.Empty;
    public string? StoreLocation { get; set; }
    public DateTime DateConsigned { get; set; } = DateTime.UtcNow;
    public DateTime? ExpirationDate { get; set; }
    public string? PhotoPaths { get; set; }
    public string? Notes { get; set; }
}
