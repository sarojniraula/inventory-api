using System.ComponentModel.DataAnnotations;

namespace InventoryAPI.Models.Requests;

public class CreateStockLocationRequest
{
    [Required]
    [MaxLength(200)]
    public required string Name { get; set; }
}