namespace ProjectManagement.Application.Interfaces;

public interface IOrganizationAuthorizationService
{
    Task<bool> HasPermissionAsync(
        Guid organizationId,
        Guid userId,
        string permissionCode);
}
