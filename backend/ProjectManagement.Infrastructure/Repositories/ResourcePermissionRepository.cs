using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Infrastructure.Data;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Infrastructure.Repositories;

public class ResourcePermissionRepository(AppDbContext context)
    : IResourcePermissionRepository
{
    public async Task AddAsync(ResourcePermission permission)
    {
        await context.ResourcePermissions.AddAsync(permission);
    }

    public async Task<IReadOnlyList<ResourcePermission>>
        GetByOrganizationIdAsync(Guid organizationId)
    {
        return await context.ResourcePermissions
            .AsNoTracking()
            .Where(p => p.OrganizationId == organizationId)
            .OrderBy(p => p.ResourceType)
            .ToListAsync();
    }

    public async Task<ResourcePermission?> GetByIdAndOrganizationAsync(
        Guid organizationId,
        Guid permissionId)
    {
        return await context.ResourcePermissions.FirstOrDefaultAsync(
            p => p.Id == permissionId &&
                 p.OrganizationId == organizationId);
    }

    public Task<bool> ExistsAsync(
        Guid organizationId,
        string resourceType,
        Guid resourceId,
        Guid userId,
        Guid teamId)
    {
        return context.ResourcePermissions.AnyAsync(p =>
            p.OrganizationId == organizationId &&
            p.ResourceType == resourceType &&
            p.ResourceId == resourceId &&
            p.UserId == userId &&
            p.TeamId == teamId);
    }

    public Task UpdateAsync(ResourcePermission permission)
    {
        // GetByOrganizationIdAsync is AsNoTracking, so a changed row must be
        // attached explicitly or SaveChanges silently writes nothing.
        context.ResourcePermissions.Update(permission);
        return Task.CompletedTask;
    }

    public Task RemoveAsync(ResourcePermission permission)
    {
        context.ResourcePermissions.Remove(permission);
        return Task.CompletedTask;
    }
}
