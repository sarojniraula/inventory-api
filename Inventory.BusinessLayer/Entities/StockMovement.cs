using Inventory.BusinessLayer.Enums;

namespace Inventory.BusinessLayer.Entities;

public class StockMovement
{
    public long Id { get; set; }

    public long OrganizationId { get; set; }

    public long InventoryItemId { get; set; }

    public InventoryItem InventoryItem { get; set; } = null!;

    public int QuantityChange { get; set; }

    public StockMovementReason Reason { get; set; }

    public int BalanceAfter { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}