using System.ComponentModel.DataAnnotations;

namespace InventoryAPI.Models.Requests;

public class CreateProductRequest
{
    [Required]
    [MaxLength(200)]
    public required string Name { get; set; }

    [Required]
    [MaxLength(100)]
    public required string Sku { get; set; }
}