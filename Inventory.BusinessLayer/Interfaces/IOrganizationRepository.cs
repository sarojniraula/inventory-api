using Inventory.BusinessLayer.Entities;

namespace Inventory.BusinessLayer.Interfaces;

public interface IOrganizationRepository
{
    Task<Organization?> GetByIdAsync(long id);
    Task AddAsync(Organization organization);
}