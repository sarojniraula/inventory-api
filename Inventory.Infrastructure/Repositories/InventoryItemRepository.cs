using Inventory.BusinessLayer.Entities;
using Inventory.BusinessLayer.Interfaces.Repositories;
using Inventory.Infrastructure.Data;

namespace Inventory.Infrastructure.Repositories;

public class InventoryItemRepository : IInventoryItemRepository
{
    private readonly InventoryDbContext _context;

    public InventoryItemRepository(InventoryDbContext context)
    {
        _context = context;
    }

    public async Task<InventoryItem?> GetByIdAsync(
        long organizationId, long id)
    {
        return await _context.QuerySingleOrDefaultAsync<InventoryItem>(
            "get_inventory_item_by_id", organizationId, id);
    }

    public async Task<InventoryItem?> GetByProductAndLocationAsync(
        long organizationId, long productId, long stockLocationId)
    {
        return await _context.QuerySingleOrDefaultAsync<InventoryItem>(
            "get_inventory_item_by_product_and_location",
            organizationId, productId, stockLocationId);
    }

    public async Task AddAsync(InventoryItem inventoryItem)
    {
        var result = await _context.QuerySingleAsync<InventoryItem>(
            "create_inventory_item",
            inventoryItem.OrganizationId,
            inventoryItem.ProductId,
            inventoryItem.StockLocationId);

        inventoryItem.Id = result.Id;
        inventoryItem.Quantity = result.Quantity;
        inventoryItem.ReservedQuantity = result.ReservedQuantity;
    }
}