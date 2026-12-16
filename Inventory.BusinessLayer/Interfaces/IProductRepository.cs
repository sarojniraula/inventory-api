using Inventory.BusinessLayer.Entities;

namespace Inventory.BusinessLayer.Interfaces;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(long organizationId, long id);

    Task<Product?> GetBySkuAsync(long organizationId, string sku);

    Task AddAsync(Product product);
}