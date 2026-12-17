namespace ProjectManagement.Application.Interfaces;

public interface IOrganizationAuthorizationService
{
    Task<bool> HasPermissionAsync(
        Guid organizationId,
        Guid userId,
        string permissionCode);

    Task<bool> HasOrganizationRoleAsync(
        Guid organizationId,
        Guid userId,
        params string[] roleNames);
}