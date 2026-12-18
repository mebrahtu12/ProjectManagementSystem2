using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Application.Services;

public class OrganizationAuthorizationService(
    IOrganizationMemberRepository memberRepository,
    IMemberRoleRepository memberRoleRepository,
    IRolePermissionRepository rolePermissionRepository,
    IPermissionRepository permissionRepository,
    IRoleRepository roleRepository)
    : IOrganizationAuthorizationService
{
    public async Task<bool> HasPermissionAsync(
        Guid organizationId,
        Guid userId,
        string permissionCode)
    {
        var membership =
            await memberRepository.GetByOrganizationAndUserAsync(
                organizationId,
                userId);

        if (membership is null)
            return false;

        var memberRoles =
            await memberRoleRepository.GetByOrganizationMemberIdAsync(
                membership.Id);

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

    public async Task<bool> HasOrganizationRoleAsync(
        Guid organizationId,
        Guid userId,
        params string[] roleNames)
    {
        var membership =
            await memberRepository.GetByOrganizationAndUserAsync(
                organizationId,
                userId);

        if (membership is null)
            return false;

        var assignedRoles =
            await memberRoleRepository.GetByOrganizationMemberIdAsync(
                membership.Id);

        var organizationRoles =
            await roleRepository.GetByOrganizationIdAsync(
                organizationId);

        var allowedRoleNames = roleNames
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        return organizationRoles.Any(role =>
            assignedRoles.Any(assigned =>
                assigned.RoleId == role.Id) &&
            allowedRoleNames.Contains(role.Name));
    }
}