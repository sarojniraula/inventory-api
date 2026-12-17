using Inventory.BusinessLayer.Entities;

namespace Inventory.BusinessLayer.Interfaces.Services;

public interface IInventoryItemService
{
    Task<InventoryItem?> GetByIdAsync(long organizationId, long id);

    Task<InventoryItem?> GetByProductAndLocationAsync(long organizationId, long productId, long stockLocationId);

    Task<InventoryItem> CreateAsync(long organizationId, long productId, long stockLocationId);
}