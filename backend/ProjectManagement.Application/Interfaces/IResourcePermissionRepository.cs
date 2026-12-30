using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface IResourcePermissionRepository
{
    Task AddAsync(ResourcePermission permission);

    Task<IReadOnlyList<ResourcePermission>> GetByOrganizationIdAsync(
        Guid organizationId);

    Task<ResourcePermission?> GetByIdAndOrganizationAsync(
        Guid organizationId,
        Guid permissionId);

    Task<bool> ExistsAsync(
        Guid organizationId,
        string resourceType,
        Guid resourceId,
        Guid userId,
        Guid teamId);

    Task UpdateAsync(ResourcePermission permission);

    Task RemoveAsync(ResourcePermission permission);
}
