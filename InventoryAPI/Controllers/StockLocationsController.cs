using Microsoft.AspNetCore.Mvc;
using Inventory.BusinessLayer.Entities;
using Inventory.BusinessLayer.Interfaces.Services;
using InventoryAPI.Models.Requests;
using InventoryAPI.Models.Responses;

namespace InventoryAPI.Controllers;

[ApiController]
[Route("api/organizations/{organizationId:long}/stocklocations")]
public class StockLocationsController : ControllerBase
{
    private readonly IStockLocationService _service;

    public StockLocationsController(IStockLocationService service)
    {
        _service = service;
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<StockLocationResponse>> GetById(
        long organizationId, long id)
    {
        var stockLocation = await _service.GetByIdAsync(organizationId, id);

        if (stockLocation is null)
            return NotFound();

        return Ok(MapToResponse(stockLocation));
    }

    [HttpGet]
    public async Task<ActionResult<List<StockLocationResponse>>> GetAll(
        long organizationId)
    {
        var stockLocations = await _service.GetAllAsync(organizationId);

        return Ok(stockLocations.Select(MapToResponse).ToList());
    }

    [HttpPost]
    public async Task<ActionResult<StockLocationResponse>> Create(
        long organizationId, CreateStockLocationRequest request)
    {
        var stockLocation = await _service.CreateAsync(
            organizationId, request.Name);

        var response = MapToResponse(stockLocation);

        return CreatedAtAction(
            nameof(GetById),
            new { organizationId, id = response.Id },
            response);
    }

    private static StockLocationResponse MapToResponse(
        StockLocation stockLocation)
    {
        return new StockLocationResponse
        {
            Id = stockLocation.Id,
            Name = stockLocation.Name,
            OrganizationId = stockLocation.OrganizationId
        };
    }
}