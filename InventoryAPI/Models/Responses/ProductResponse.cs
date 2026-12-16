namespace InventoryAPI.Models.Responses;

public class ProductResponse
{
    public long Id { get; set; }

    public required string Name { get; set; }

    public required string Sku { get; set; }

    public long OrganizationId { get; set; }
}