using Inventory.BusinessLayer.Interfaces.Services;
using Inventory.BusinessLayer.Entities;
using InventoryAPI.Models.Requests;
using InventoryAPI.Models.Responses;
using Microsoft.AspNetCore.Mvc;

namespace InventoryAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrganizationsController : ControllerBase
{
    private readonly IOrganizationService _service;

    public OrganizationsController(IOrganizationService service)
    {
        _service = service;
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<OrganizationResponse>> GetById(long id)
    {
        var organization = await _service.GetByIdAsync(id);

        if (organization is null)
        {
            return NotFound();
        }

        return Ok(MapToResponse(organization));
    }

    [HttpPost]
    public async Task<ActionResult<OrganizationResponse>> Create(
        CreateOrganizationRequest request)
    {
        var organization = await _service.CreateAsync(request.Name);

        var response = MapToResponse(organization);

        return CreatedAtAction(
            nameof(GetById),
            new { id = response.Id },
            response);
    }

    private static OrganizationResponse MapToResponse(
        Organization organization)
    {
        return new OrganizationResponse
        {
            Id = organization.Id,
            Name = organization.Name
        };
    }
}