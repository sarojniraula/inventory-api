using Inventory.BusinessLayer.Entities;
using Inventory.BusinessLayer.Interfaces.Repositories;
using Inventory.BusinessLayer.Interfaces.Services;

namespace Inventory.BusinessLayer.Services;

public class InventoryItemService : IInventoryItemService
{
    private readonly IInventoryItemRepository _repository;

    public InventoryItemService(IInventoryItemRepository repository)
    {
        _repository = repository;
    }

    public async Task<InventoryItem?> GetByIdAsync(
        long organizationId, long id)
    {
        return await _repository.GetByIdAsync(organizationId, id);
    }

    public async Task<InventoryItem?> GetByProductAndLocationAsync(
        long organizationId, long productId, long stockLocationId)
    {
        return await _repository.GetByProductAndLocationAsync(
            organizationId, productId, stockLocationId);
    }

    public async Task<InventoryItem> CreateAsync(
        long organizationId, long productId, long stockLocationId)
    {
        if (organizationId <= 0)
            throw new ArgumentException("Invalid organization ID.");

        if (productId <= 0)
            throw new ArgumentException("Invalid product ID.");

        if (stockLocationId <= 0)
            throw new ArgumentException("Invalid stock location ID.");

        var inventoryItem = new InventoryItem
        {
            OrganizationId = organizationId,
            ProductId = productId,
            StockLocationId = stockLocationId,
            Quantity = 0,
            ReservedQuantity = 0
        };

        await _repository.AddAsync(inventoryItem);

        return inventoryItem;
    }
}