using Inventory.BusinessLayer.Entities;

namespace Inventory.BusinessLayer.Interfaces.Services;

public interface IStockLocationService
{
    Task<StockLocation?> GetByIdAsync(long organizationId, long id);

    Task<List<StockLocation>> GetAllAsync(long organizationId);

    Task<StockLocation> CreateAsync(long organizationId, string name);
}