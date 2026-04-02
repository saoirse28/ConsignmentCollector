namespace ConsignmentCollector.Domain.Entities;

/// <summary>
/// Persistent store profile — one row per consignment store the user uses.
/// </summary>
public class Store
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? ContactPerson { get; set; }
    public string? Notes { get; set; }
    public decimal CommissionRate { get; set; } = 0.40m;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
