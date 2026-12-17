using Inventory.BusinessLayer.Entities;

namespace Inventory.BusinessLayer.Interfaces.Repositories;

public interface IStockLocationRepository
{
    Task<StockLocation?> GetByIdAsync(long organizationId, long id);

    Task<List<StockLocation>> GetAllAsync(long organizationId);

    Task AddAsync(StockLocation stockLocation);
}