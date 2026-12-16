using Inventory.BusinessLayer.Enums;

namespace Inventory.BusinessLayer.Entities;

public class Reservation
{
    public long Id { get; set; }

    public long OrganizationId { get; set; }

    public long InventoryItemId { get; set; }
    public InventoryItem InventoryItem { get; set; } = null!;

    public int Quantity { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }

    public ReservationStatus Status { get; set; }
        = ReservationStatus.Pending;
}