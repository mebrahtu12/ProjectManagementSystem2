
using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Infrastructure.Data;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Infrastructure.Repositories;

public class PermissionRepository(AppDbContext context)
    : IPermissionRepository
{
    public async Task<IReadOnlyList<Permission>> GetAllAsync()
    {
        return await context.Permissions
            .AsNoTracking()
            .OrderBy(permission => permission.Code)
            .ToListAsync();
    }

    public async Task<Permission?> GetByCodeAsync(string code)
    {
        return await context.Permissions.FirstOrDefaultAsync(
            permission => permission.Code == code);
    }

    public async Task AddAsync(Permission permission)
    {
        await context.Permissions.AddAsync(permission);
    }

    public async Task<Permission?> GetByIdAsync(Guid id)
    {
        return await context.Permissions
            .AsNoTracking()
            .FirstOrDefaultAsync(permission => permission.Id == id);
    }
}
