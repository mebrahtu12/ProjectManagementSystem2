
using System.Linq;
using System.Collections.Generic;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;


namespace ProjectManagement.Application.Services;

public class RoleService(
    IRoleRepository roleRepository,
    IPermissionRepository permissionRepository,
    IRolePermissionRepository rolePermissionRepository,
    IMemberRoleRepository memberRoleRepository,
    IUnitOfWork unitOfWork) : IRoleService
{
    public async Task InitializeOrganizationRolesAsync(
        Guid organizationId,
        Guid organizationMemberId)
    {
        // 1. Ensure the default permissions exist.
        var permissions = new Dictionary<string, Permission>();

        foreach (var item in DefaultPermissions.All)
        {
            var permission = await permissionRepository.GetByCodeAsync(
                item.Key);

            if (permission is null)
            {
                permission = new Permission
                {
                    Code = item.Key,
                    Description = item.Value
                };

                await permissionRepository.AddAsync(permission);
            }

            permissions[item.Key] = permission;
        }

        // 2. Define the permissions for each default role.
        var rolePermissions = new Dictionary<string, string[]>
        {
            [RoleNames.Owner] = DefaultPermissions.All.Keys.ToArray(),

            [RoleNames.Admin] =
            [
                PermissionCodes.OrganizationRead,
                PermissionCodes.MembersRead,
                PermissionCodes.MembersManage,
                PermissionCodes.TeamsRead,
                PermissionCodes.TeamsManage,
                PermissionCodes.ProjectsRead,
                PermissionCodes.ProjectsManage,
                PermissionCodes.TasksRead,
                PermissionCodes.TasksManage
            ],

            [RoleNames.Member] =
            [
                PermissionCodes.OrganizationRead,
                PermissionCodes.MembersRead,
                PermissionCodes.TeamsRead,
                PermissionCodes.ProjectsRead,
                PermissionCodes.TasksRead
            ]
        };

        Role? ownerRole = null;

        // 3. Create roles and connect their permissions.
        foreach (var roleDefinition in rolePermissions)
        {
            var role = await roleRepository.GetByNameAsync(
                organizationId,
                roleDefinition.Key);

            if (role is null)
            {
                role = new Role
                {
                    OrganizationId = organizationId,
                    Name = roleDefinition.Key,
                    Scope = "Organization",
                    IsSystem = true
                };

                await roleRepository.AddAsync(role);
            }

            if (role.Name == RoleNames.Owner)
            {
                ownerRole = role;
            }

            var existingLinks =
                await rolePermissionRepository.GetByRoleIdAsync(role.Id);

            var existingPermissionIds = existingLinks
                .Select(link => link.PermissionId)
                .ToHashSet();

            foreach (var permissionCode in roleDefinition.Value)
            {
                var permission = permissions[permissionCode];

                if (!existingPermissionIds.Contains(permission.Id))
                {
                    await rolePermissionRepository.AddAsync(
                        new RolePermission
                        {
                            RoleId = role.Id,
                            PermissionId = permission.Id
                        });
                }
            }
        }

        // 4. Assign the Owner role to the organization creator.
        if (ownerRole is null)
        {
            ownerRole = await roleRepository.GetByNameAsync(
                organizationId,
                RoleNames.Owner);
        }

        if (ownerRole is null)
        {
            throw new InvalidOperationException(
                "The organization Owner role could not be created.");
        }

        var existingMemberRoles =
            await memberRoleRepository.GetByOrganizationMemberIdAsync(
                organizationMemberId);

        var alreadyOwner = existingMemberRoles.Any(
            item => item.RoleId == ownerRole.Id);

        if (!alreadyOwner)
        {
            await memberRoleRepository.AddAsync(new MemberRole
            {
                OrganizationMemberId = organizationMemberId,
                RoleId = ownerRole.Id
            });
        }

        // 5. Save all changes.
        await unitOfWork.SaveChangesAsync();
    }
}
