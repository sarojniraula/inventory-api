namespace Inventory.BusinessLayer.Entities;

public class StockLocation
{
    public long Id { get; set; }
    public required string Name { get; set; }

    public long OrganizationId { get; set; }
    public Organization Organization { get; set; } = null!;
}