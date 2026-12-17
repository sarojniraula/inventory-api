using Microsoft.AspNetCore.Mvc;
using Inventory.BusinessLayer.Entities;
using Inventory.BusinessLayer.Interfaces.Services;
using InventoryAPI.Models.Requests;
using InventoryAPI.Models.Responses;

namespace InventoryAPI.Controllers;

[ApiController]
[Route("api/organizations/{organizationId:long}/inventory")]
public class InventoryItemsController : ControllerBase
{
    private readonly IInventoryItemService _service;

    public InventoryItemsController(IInventoryItemService service)
    {
        _service = service;
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<InventoryItemResponse>> GetById(
        long organizationId, long id)
    {
        var item = await _service.GetByIdAsync(organizationId, id);

        if (item is null)
            return NotFound();

        return Ok(MapToResponse(item));
    }

    [HttpGet("product/{productId:long}/location/{stockLocationId:long}")]
    public async Task<ActionResult<InventoryItemResponse>> GetByProductAndLocation(
        long organizationId, long productId, long stockLocationId)
    {
        var item = await _service.GetByProductAndLocationAsync(
            organizationId, productId, stockLocationId);

        if (item is null)
            return NotFound();

        return Ok(MapToResponse(item));
    }

    [HttpPost]
    public async Task<ActionResult<InventoryItemResponse>> Create(
        long organizationId, CreateInventoryItemRequest request)
    {
        var item = await _service.CreateAsync(
            organizationId, request.ProductId, request.StockLocationId);

        var response = MapToResponse(item);

        return CreatedAtAction(
            nameof(GetById),
            new { organizationId, id = response.Id },
            response);
    }

    private static InventoryItemResponse MapToResponse(InventoryItem item)
    {
        return new InventoryItemResponse
        {
            Id = item.Id,
            OrganizationId = item.OrganizationId,
            ProductId = item.ProductId,
            StockLocationId = item.StockLocationId,
            Quantity = item.Quantity,
            ReservedQuantity = item.ReservedQuantity,
            AvailableQuantity = item.AvailableQuantity
        };
    }
}