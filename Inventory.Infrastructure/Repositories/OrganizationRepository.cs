using Inventory.BusinessLayer.Entities;
using Inventory.BusinessLayer.Interfaces.Repositories;
using Inventory.Infrastructure.Data;

namespace Inventory.Infrastructure.Repositories;

public class OrganizationRepository : IOrganizationRepository
{
    private readonly InventoryDbContext _context;

    public OrganizationRepository(InventoryDbContext context)
    {
        _context = context;
    }

    public async Task<Organization?> GetByIdAsync(long id)
    {
        return await _context.QuerySingleOrDefaultAsync<Organization>(
            "get_organization_by_id", id);
    }

    public async Task AddAsync(Organization organization)
    {
        var result = await _context.QuerySingleAsync<Organization>(
            "create_organization", organization.Name);

        organization.Id = result.Id;
    }
}