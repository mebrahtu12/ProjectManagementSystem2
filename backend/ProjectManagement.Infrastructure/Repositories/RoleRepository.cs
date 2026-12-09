
using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Infrastructure.Data;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Infrastructure.Repositories;

public class RoleRepository(AppDbContext context) : IRoleRepository
{
    public async Task<Role?> GetByNameAsync(
        Guid organizationId,
        string name)
    {
        return await context.Roles.FirstOrDefaultAsync(role =>
            role.OrganizationId == organizationId &&
            role.Name == name);
    }

    public async Task<IReadOnlyList<Role>> GetByOrganizationIdAsync(
        Guid organizationId)
    {
        return await context.Roles
            .AsNoTracking()
            .Where(role => role.OrganizationId == organizationId)
            .OrderBy(role => role.Name)
            .ToListAsync();
    }

    public async Task AddAsync(Role role)
    {
        await context.Roles.AddAsync(role);
    }
}
