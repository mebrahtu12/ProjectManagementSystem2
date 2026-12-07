using ProjectManagement.Application.DTOs.ResourcePermissions;

namespace ProjectManagement.Application.Interfaces;

public interface IResourcePermissionService
{
    Task<ResourcePermissionResponseDto> CreateAsync(
        Guid organizationId,
        CreateResourcePermissionDto dto);

    Task<IReadOnlyList<ResourcePermissionResponseDto>> GetAllAsync(
        Guid organizationId);

    Task<ResourcePermissionResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid permissionId);

    Task<ResourcePermissionResponseDto> UpdateAsync(
        Guid organizationId,
        Guid permissionId,
        UpdateResourcePermissionDto dto);

    Task DeleteAsync(
        Guid organizationId,
        Guid permissionId);
}
