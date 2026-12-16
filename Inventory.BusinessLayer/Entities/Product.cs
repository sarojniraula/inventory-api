namespace Inventory.BusinessLayer.Entities;

public class Product
{
    public long Id { get; set; }
    public required string Name { get; set; }
    public required string Sku { get; set; }

    public long OrganizationId { get; set; }
    public Organization Organization { get; set; } = null!;
}