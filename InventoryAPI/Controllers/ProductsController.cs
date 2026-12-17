using Microsoft.AspNetCore.Mvc;
using Inventory.BusinessLayer.Entities;
using Inventory.BusinessLayer.Interfaces.Services;
using InventoryAPI.Models.Requests;
using InventoryAPI.Models.Responses;

namespace InventoryAPI.Controllers;

[ApiController]
[Route("api/organizations/{organizationId:long}/products")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;

    public ProductsController(IProductService service)
    {
        _service = service;
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<ProductResponse>> GetById(
        long organizationId, long id)
    {
        var product = await _service.GetByIdAsync(organizationId, id);

        if (product is null)
            return NotFound();

        return Ok(MapToResponse(product));
    }

    [HttpGet("sku/{sku}")]
    public async Task<ActionResult<ProductResponse>> GetBySku(
        long organizationId, string sku)
    {
        var product = await _service.GetBySkuAsync(organizationId, sku);

        if (product is null)
            return NotFound();

        return Ok(MapToResponse(product));
    }

    [HttpPost]
    public async Task<ActionResult<ProductResponse>> Create(
        long organizationId, CreateProductRequest request)
    {
        var product = await _service.CreateAsync(
            organizationId, request.Name, request.Sku);

        var response = MapToResponse(product);

        return CreatedAtAction(
            nameof(GetById),
            new { organizationId, id = response.Id },
            response);
    }

    private static ProductResponse MapToResponse(Product product)
    {
        return new ProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            Sku = product.Sku,
            OrganizationId = product.OrganizationId
        };
    }
}