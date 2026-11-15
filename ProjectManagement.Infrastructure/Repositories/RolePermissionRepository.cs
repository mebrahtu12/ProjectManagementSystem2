
using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Infrastructure.Data;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Infrastructure.Repositories;

public class RolePermissionRepository(AppDbContext context)
    : IRolePermissionRepository
{
    public async Task AddAsync(RolePermission rolePermission)
    {
        await context.RolePermissions.AddAsync(rolePermission);
    }

    public async Task<IReadOnlyList<RolePermission>> GetByRoleIdAsync(
        Guid roleId)
    {
        return await context.RolePermissions
            .AsNoTracking()
            .Where(item => item.RoleId == roleId)
            .ToListAsync();
    }
}

