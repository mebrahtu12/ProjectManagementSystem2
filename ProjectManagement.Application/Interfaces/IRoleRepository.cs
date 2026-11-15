
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface IRoleRepository
{
    Task<Role?> GetByNameAsync(Guid organizationId, string name);

    Task<IReadOnlyList<Role>> GetByOrganizationIdAsync(
        Guid organizationId);

    Task AddAsync(Role role);
}
