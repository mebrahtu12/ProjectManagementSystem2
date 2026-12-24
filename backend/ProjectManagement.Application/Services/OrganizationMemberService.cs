
using ProjectManagement.Application.DTOs.Organizations;
using ProjectManagement.Application.DTOs.OrganizationMembers;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Application.Constants;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class OrganizationMemberService(
    IOrganizationMemberRepository memberRepository,
    IOrganizationRepository organizationRepository,
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IMemberRoleRepository memberRoleRepository,
    IUnitOfWork unitOfWork)
    : IOrganizationMemberService
{
   
public async Task<IReadOnlyList<OrganizationMemberResponseDto>?>
    GetMembersAsync(
        Guid organizationId,
        Guid requestingUserId)
{
    var isMember = await memberRepository.IsMemberAsync(
        organizationId,
        requestingUserId);

    if (!isMember)
        return null;

    var members = await memberRepository
        .GetByOrganizationIdAsync(organizationId);

    if (members.Count == 0)
        return [];

    // Retrieve all role assignments in one query.
    var memberIds = members
        .Select(member => member.Id)
        .ToList();

    var memberRoles = await memberRoleRepository
        .GetByOrganizationMemberIdsAsync(memberIds);

    // Retrieve the organization's roles in one query.
    var roles = await roleRepository
        .GetByOrganizationIdAsync(organizationId);

    var roleNamesById = roles.ToDictionary(
        role => role.Id,
        role => role.Name);

    // Map each membership to its assigned role.
    var roleNamesByMemberId = memberRoles
        .GroupBy(memberRole => memberRole.OrganizationMemberId)
        .ToDictionary(
            group => group.Key,
            group =>
            {
                var assignment = group.First();

                return roleNamesById.TryGetValue(
                    assignment.RoleId,
                    out var roleName)
                    ? roleName
                    : string.Empty;
            });

    return members.Select(member =>
        new OrganizationMemberResponseDto
        {
            Id = member.Id,
            UserId = member.UserId,
            FullName = member.User.FullName,
            Email = member.User.Email,
            Status = member.Status,
            JoinedAt = member.JoinedAt,
            RoleName = roleNamesByMemberId.TryGetValue(
                member.Id,
                out var roleName)
                ? roleName
                : string.Empty
        }).ToList();
}

    private async Task EnsureCanAssignRoleAsync(
        Guid organizationId,
        Guid requestingUserId,
        string roleName)
    {
        if (!string.Equals(
                roleName,
                RoleNames.Admin,
                StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var actor = await memberRepository
            .GetByOrganizationAndUserAsync(
                organizationId,
                requestingUserId);

        var ownerRole = await roleRepository.GetByNameAsync(
            organizationId,
            RoleNames.Owner);

        var isOwner = false;

        if (actor is not null && ownerRole is not null)
        {
            var assignments = await memberRoleRepository
                .GetByOrganizationMemberIdAsync(actor.Id);

            isOwner = assignments.Any(
                assignment => assignment.RoleId == ownerRole.Id);
        }

        if (!isOwner)
        {
            throw new InvalidOperationException(
                "Only the Owner can assign the Admin role. Admins can add Members only.");
        }
    }

    public async Task<OrganizationMemberResponseDto> AddMemberAsync(
        Guid organizationId,
        Guid requestingUserId,
        AddOrganizationMemberDto dto)
    {
        // 1. Verify that the organization exists.
        var organization = await organizationRepository
            .GetByIdAsync(organizationId);

        if (organization is null)
            throw new KeyNotFoundException(
                "Organization was not found.");

        // 2. Validate the requested role.
        var roleName = dto.RoleName.Trim();

        if (!string.Equals(
                roleName,
                RoleNames.Admin,
                StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(
                roleName,
                RoleNames.Member,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Only Admin and Member roles can be assigned.");
        }

        roleName = string.Equals(
            roleName,
            RoleNames.Admin,
            StringComparison.OrdinalIgnoreCase)
                ? RoleNames.Admin
                : RoleNames.Member;

        // Only the Owner can assign the Admin role.
        await EnsureCanAssignRoleAsync(
            organizationId,
            requestingUserId,
            roleName);

        // 3. Find the existing registered user.
        var email = dto.Email.Trim();

        var user = await userRepository.GetByEmailAsync(email);

        if (user is null)
            throw new KeyNotFoundException(
                "No registered user was found with this email.");

        // 4. Check whether a membership already exists.
        var existingMembership =
            await memberRepository.GetAnyByOrganizationAndUserAsync(
                organizationId,
                user.Id);

        OrganizationMember membership;

        if (existingMembership is not null)
        {
            if (existingMembership.Status == "Active")
            {
                throw new InvalidOperationException(
                    "This user is already an active member.");
            }

            // Reactivate the previous membership.
            membership = existingMembership;
            membership.Status = "Active";
            membership.JoinedAt = DateTimeOffset.UtcNow;

            // Remove previous role assignments.
            await memberRoleRepository
                .RemoveByOrganizationMemberIdAsync(membership.Id);
        }
        else
        {
            // Create a new membership.
            membership = new OrganizationMember
            {
                OrganizationId = organizationId,
                UserId = user.Id,
                Status = "Active",
                JoinedAt = DateTimeOffset.UtcNow
            };

            await memberRepository.AddAsync(membership);
        }

        // 5. Find the requested organization-specific role.
        var role = await roleRepository.GetByNameAsync(
            organizationId,
            roleName);

        if (role is null)
        {
            throw new InvalidOperationException(
                $"The {roleName} role does not exist in this organization.");
        }

        // Assign the role to the membership.
        await memberRoleRepository.AddAsync(new MemberRole
        {
            OrganizationMemberId = membership.Id,
            RoleId = role.Id,
            AssignedAt = DateTimeOffset.UtcNow
        });

        // Save membership and role assignment together.
        await unitOfWork.SaveChangesAsync();

        return new OrganizationMemberResponseDto
        {
            Id = membership.Id,
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Status = membership.Status,
            JoinedAt = membership.JoinedAt
        };
    }


    public async Task<OrganizationMemberResponseDto> UpdateMemberAsync(
        Guid organizationId,
        Guid memberId,
        Guid requestingUserId,
        UpdateOrganizationMemberDto dto)
    {
        // Require at least one update.
        if (string.IsNullOrWhiteSpace(dto.Status) &&
            string.IsNullOrWhiteSpace(dto.RoleName))
        {
            throw new InvalidOperationException(
                "Provide a status or role to update.");
        }

        // Find the membership within this organization.
        var membership =
            await memberRepository.GetByIdAndOrganizationAsync(
                organizationId,
                memberId);

        if (membership is null)
        {
            throw new KeyNotFoundException(
                "Organization membership was not found.");
        }

        // Find the Owner role for this organization.
        var ownerRole = await roleRepository.GetByNameAsync(
            organizationId,
            RoleNames.Owner);

        if (ownerRole is null)
        {
            throw new InvalidOperationException(
                "The organization Owner role was not found.");
        }

        // Check whether the target membership is an Owner.
        var currentAssignments =
            await memberRoleRepository.GetByOrganizationMemberIdAsync(
                membership.Id);

        var isOwner = currentAssignments.Any(
            assignment => assignment.RoleId == ownerRole.Id);

        // Never allow changing an Owner's role through this endpoint.
        if (isOwner && !string.IsNullOrWhiteSpace(dto.RoleName))
        {
            throw new InvalidOperationException(
                "An Owner's role cannot be changed through this endpoint.");
        }

        // Prevent deactivating the only active Owner.
        if (isOwner &&
            string.Equals(
                dto.Status,
                "Inactive",
                StringComparison.OrdinalIgnoreCase))
        {
            var activeMembers =
                await memberRepository.GetByOrganizationIdAsync(
                    organizationId);

            var activeOwnerCount = 0;

            foreach (var activeMember in activeMembers)
            {
                var assignments =
                    await memberRoleRepository.GetByOrganizationMemberIdAsync(
                        activeMember.Id);

                if (assignments.Any(
                        assignment => assignment.RoleId == ownerRole.Id))
                {
                    activeOwnerCount++;
                }
            }

            if (activeOwnerCount <= 1)
            {
                throw new InvalidOperationException(
                    "You cannot deactivate the only active Owner.");
            }
        }

        // Update membership status when provided.
        if (!string.IsNullOrWhiteSpace(dto.Status))
        {
            membership.Status = dto.Status.Trim();
        }

        // Update role when provided.
        if (!string.IsNullOrWhiteSpace(dto.RoleName))
        {
            var roleName = dto.RoleName.Trim();

            if (!string.Equals(
                    roleName,
                    RoleNames.Admin,
                    StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(
                    roleName,
                    RoleNames.Member,
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Only Admin and Member roles can be assigned.");
            }

            roleName = string.Equals(
                roleName,
                RoleNames.Admin,
                StringComparison.OrdinalIgnoreCase)
                    ? RoleNames.Admin
                    : RoleNames.Member;

            // Only the Owner can assign the Admin role.
            await EnsureCanAssignRoleAsync(
                organizationId,
                requestingUserId,
                roleName);

            var newRole = await roleRepository.GetByNameAsync(
                organizationId,
                roleName);

            if (newRole is null)
            {
                throw new InvalidOperationException(
                    $"The {roleName} role was not found.");
            }

            await memberRoleRepository.RemoveByOrganizationMemberIdAsync(
                membership.Id);

            await memberRoleRepository.AddAsync(new MemberRole
            {
                OrganizationMemberId = membership.Id,
                RoleId = newRole.Id,
                AssignedAt = DateTimeOffset.UtcNow
            });
        }

        await unitOfWork.SaveChangesAsync();

        return new OrganizationMemberResponseDto
        {
            Id = membership.Id,
            UserId = membership.UserId,
            FullName = membership.User.FullName,
            Email = membership.User.Email,
            Status = membership.Status,
            JoinedAt = membership.JoinedAt
        };
    }


    public async Task RemoveMemberAsync(
    Guid organizationId,
    Guid memberId)
    {
        // Find the member in this organization.
        var member = await memberRepository.GetByIdAndOrganizationAsync(
            organizationId,
            memberId);

        if (member == null)
            throw new KeyNotFoundException("Organization member not found.");

        if (member.Status == "Inactive")
            throw new InvalidOperationException(
                "This member is already inactive.");

        // Find the Owner role.
        var ownerRole = await roleRepository.GetByNameAsync(
            organizationId,
            RoleNames.Owner);

        if (ownerRole == null)
            throw new InvalidOperationException(
                "Owner role was not found.");

        // Get this member's role assignments.
        var memberRoles = await memberRoleRepository
            .GetByOrganizationMemberIdAsync(member.Id);

        var isOwner = memberRoles.Any(role =>
            role.RoleId == ownerRole.Id);

        // Protect the organization from losing its only Owner.
        if (isOwner)
        {
            var activeMembers = await memberRepository
                .GetByOrganizationIdAsync(organizationId);

            var ownerCount = 0;

            foreach (var activeMember in activeMembers)
            {
                var assignments = await memberRoleRepository
                    .GetByOrganizationMemberIdAsync(activeMember.Id);

                if (assignments.Any(role =>
                    role.RoleId == ownerRole.Id))
                {
                    ownerCount++;
                }
            }

            if (ownerCount <= 1)
            {
                throw new InvalidOperationException(
                    "The only Owner cannot be removed. Assign another Owner first.");
            }
        }

        // Deactivate membership.
        member.Status = "Inactive";

        // Remove all role assignments.
        await memberRoleRepository.RemoveByOrganizationMemberIdAsync(
            member.Id);

        // Save changes.
        await unitOfWork.SaveChangesAsync();
    }

}
