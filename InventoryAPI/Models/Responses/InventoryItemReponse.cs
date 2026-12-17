namespace InventoryAPI.Models.Responses;

public class InventoryItemResponse
{
    public long Id { get; set; }

    public long OrganizationId { get; set; }

    public long ProductId { get; set; }

    public long StockLocationId { get; set; }

    public int Quantity { get; set; }

    public int ReservedQuantity { get; set; }

    public int AvailableQuantity { get; set; }
}