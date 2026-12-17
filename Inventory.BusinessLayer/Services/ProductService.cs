using Inventory.BusinessLayer.Entities;
using Inventory.BusinessLayer.Interfaces.Repositories;
using Inventory.BusinessLayer.Interfaces.Services;

namespace Inventory.BusinessLayer.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<Product?> GetByIdAsync(long organizationId, long id)
    {
        return await _repository.GetByIdAsync(organizationId, id);
    }

    public async Task<Product?> GetBySkuAsync(long organizationId, string sku)
    {
        return await _repository.GetBySkuAsync(organizationId, sku);
    }

    public async Task<Product> CreateAsync(
        long organizationId, string name, string sku)
    {
        if (organizationId <= 0)
            throw new ArgumentException("Invalid organization ID.");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name is required.");

        if (string.IsNullOrWhiteSpace(sku))
            throw new ArgumentException("SKU is required.");

        var product = new Product
        {
            OrganizationId = organizationId,
            Name = name.Trim(),
            Sku = sku.Trim()
        };

        await _repository.AddAsync(product);

        return product;
    }
}