using Inventory.BusinessLayer.Entities;

namespace Inventory.BusinessLayer.Interfaces.Repositories;

public interface IInventoryItemRepository
{
    Task<InventoryItem?> GetByIdAsync(long organizationId, long id);

    Task<InventoryItem?> GetByProductAndLocationAsync(long organizationId, long productId, long stockLocationId);

    Task AddAsync(InventoryItem inventoryItem);
}