namespace InventoryAPI.Models.Responses;

public class StockLocationResponse
{
    public long Id { get; set; }

    public required string Name { get; set; }

    public long OrganizationId { get; set; }
}