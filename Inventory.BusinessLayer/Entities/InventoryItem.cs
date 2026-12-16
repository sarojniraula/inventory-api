namespace Inventory.BusinessLayer.Entities;

public class InventoryItem
{
    public long Id { get; set; }

    public long ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public long OrganizationId { get; set; }

    public long StockLocationId { get; set; }
    public StockLocation StockLocation { get; set; } = null!;

    public int Quantity { get; set; }
    public int ReservedQuantity { get; set; }

    public int AvailableQuantity => Quantity - ReservedQuantity;
}