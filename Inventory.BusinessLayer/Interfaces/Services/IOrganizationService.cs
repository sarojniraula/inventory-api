using Inventory.BusinessLayer.Entities;

namespace Inventory.BusinessLayer.Interfaces.Services;

public interface IOrganizationService
{
    Task<Organization?> GetByIdAsync(long id);

    Task<Organization> CreateAsync(string name);
}