using System.ComponentModel.DataAnnotations;

namespace InventoryAPI.Models.Requests;

public class CreateInventoryItemRequest
{
    [Range(1, long.MaxValue)]
    public long ProductId { get; set; }

    [Range(1, long.MaxValue)]
    public long StockLocationId { get; set; }
}