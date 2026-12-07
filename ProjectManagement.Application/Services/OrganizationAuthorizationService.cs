
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Application.Services;

public class OrganizationAuthorizationService(
    IOrganizationMemberRepository memberRepository,
    IMemberRoleRepository memberRoleRepository,
    IRolePermissionRepository rolePermissionRepository,
    IPermissionRepository permissionRepository)
    : IOrganizationAuthorizationService
{
    public async Task<bool> HasPermissionAsync(
        Guid organizationId,
        Guid userId,
        string permissionCode)
    {
        // 1. Find the user's active organization membership.
        var membership =
            await memberRepository.GetByOrganizationAndUserAsync(
                organizationId,
                userId);

        if (membership is null)
            return false;

        // 2. Get the roles assigned to this membership.
        var memberRoles =
            await memberRoleRepository.GetByOrganizationMemberIdAsync(
                membership.Id);

        // 3. Check the permissions attached to each role.
        foreach (var memberRole in memberRoles)
        {
            var rolePermissions =
                await rolePermissionRepository.GetByRoleIdAsync(
                    memberRole.RoleId);

            foreach (var rolePermission in rolePermissions)
            {
                var permission =
                    await permissionRepository.GetByIdAsync(
                        rolePermission.PermissionId);

                if (permission?.Code == permissionCode)
                    return true;
            }
        }

        return false;
    }
}
