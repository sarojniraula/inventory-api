using Inventory.BusinessLayer.Entities;
using Inventory.BusinessLayer.Interfaces.Repositories;
using Inventory.BusinessLayer.Interfaces.Services;

namespace Inventory.BusinessLayer.Services;

public class StockLocationService : IStockLocationService
{
    private readonly IStockLocationRepository _repository;

    public StockLocationService(IStockLocationRepository repository)
    {
        _repository = repository;
    }

    public async Task<StockLocation?> GetByIdAsync(long organizationId, long id)
    {
        return await _repository.GetByIdAsync(organizationId, id);
    }

    public async Task<List<StockLocation>> GetAllAsync(long organizationId)
    {
        return await _repository.GetAllAsync(organizationId);
    }

    public async Task<StockLocation> CreateAsync(long organizationId, string name)
    {
        if (organizationId <= 0)
            throw new ArgumentException("Invalid organization ID.");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Stock location name is required.");

        var stockLocation = new StockLocation
        {
            OrganizationId = organizationId,
            Name = name.Trim()
        };

        await _repository.AddAsync(stockLocation);

        return stockLocation;
    }
}