using Inventory.BusinessLayer.Entities;
using Inventory.BusinessLayer.Interfaces.Repositories;
using Inventory.Infrastructure.Data;

namespace Inventory.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly InventoryDbContext _context;

    public ProductRepository(InventoryDbContext context)
    {
        _context = context;
    }

    public async Task<Product?> GetByIdAsync(long organizationId, long id)
    {
        return await _context.QuerySingleOrDefaultAsync<Product>(
            "get_product_by_id", organizationId, id);
    }

    public async Task<Product?> GetBySkuAsync(long organizationId, string sku)
    {
        return await _context.QuerySingleOrDefaultAsync<Product>(
            "get_product_by_sku", organizationId, sku);
    }

    public async Task AddAsync(Product product)
    {
        var result = await _context.QuerySingleAsync<Product>(
            "create_product",
            product.OrganizationId,
            product.Name,
            product.Sku);

        product.Id = result.Id;
    }
}