using ConsignmentCollector.Domain.Enums;

namespace ConsignmentCollector.Domain.Entities;

/// <summary>
/// Represents a single item held at a consignment store.
/// Tracks pricing, dates, status, and sync metadata.
/// </summary>
public class ConsignmentItem
{
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>User-facing display name.</summary>
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    /// <summary>SKU, barcode, or user-assigned identifier.</summary>
    public string? Sku { get; set; }

    public string? Category { get; set; }
    public string? Brand { get; set; }
    public string? Condition { get; set; }

    /// <summary>Price the consignment store is asking.</summary>
    public decimal AskingPrice { get; set; }

    /// <summary>Minimum price the owner will accept.</summary>
    public decimal MinPrice { get; set; }

    /// <summary>Actual sale price (null until sold).</summary>
    public decimal? SalePrice { get; set; }

    public ItemStatus Status { get; set; } = ItemStatus.Draft;

    /// <summary>Name or identifier of the consignment store.</summary>
    public string StoreName { get; set; } = string.Empty;

    /// <summary>Physical location / address of the store.</summary>
    public string? StoreLocation { get; set; }

    public DateTime DateConsigned { get; set; } = DateTime.UtcNow;

    /// <summary>When the consignment period expires.</summary>
    public DateTime? ExpirationDate { get; set; }

    public DateTime? SoldDate { get; set; }

    /// <summary>Comma-separated relative photo paths.</summary>
    public string? PhotoPaths { get; set; }

    public string? Notes { get; set; }

    // --- Sync metadata ---
    public SyncState SyncState { get; set; } = SyncState.Created;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public long Version { get; set; } = 1;
}
