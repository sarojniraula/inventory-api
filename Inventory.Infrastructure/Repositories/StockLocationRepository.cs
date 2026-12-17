using Inventory.BusinessLayer.Entities;
using Inventory.BusinessLayer.Interfaces.Repositories;
using Inventory.Infrastructure.Data;

namespace Inventory.Infrastructure.Repositories;

public class StockLocationRepository : IStockLocationRepository
{
    private readonly InventoryDbContext _context;

    public StockLocationRepository(InventoryDbContext context)
    {
        _context = context;
    }

    public async Task<StockLocation?> GetByIdAsync(long organizationId, long id)
    {
        return await _context.QuerySingleOrDefaultAsync<StockLocation>(
            "get_stock_location_by_id", organizationId, id);
    }

    public async Task<List<StockLocation>> GetAllAsync(long organizationId)
    {
        return await _context.QueryListAsync<StockLocation>(
            "get_stock_locations", organizationId);
    }

    public async Task AddAsync(StockLocation stockLocation)
    {
        var result = await _context.QuerySingleAsync<StockLocation>(
            "create_stock_location",
            stockLocation.OrganizationId,
            stockLocation.Name);

        stockLocation.Id = result.Id;
    }
}