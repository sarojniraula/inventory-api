using Inventory.BusinessLayer.Entities;

namespace Inventory.BusinessLayer.Interfaces.Services;

public interface IProductService
{
    Task<Product?> GetByIdAsync(long organizationId, long id);

    Task<Product?> GetBySkuAsync(long organizationId, string sku);

    Task<Product> CreateAsync(long organizationId, string name, string sku);
}