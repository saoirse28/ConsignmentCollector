namespace ConsignmentCollector.Domain.Enums;

/// <summary>
/// Current status of a consignment item through its lifecycle.
/// </summary>
public enum ItemStatus
{
    Draft = 0,
    Listed = 1,
    Active = 2,
    Sold = 3,
    Returned = 4,
    Expired = 5
}
