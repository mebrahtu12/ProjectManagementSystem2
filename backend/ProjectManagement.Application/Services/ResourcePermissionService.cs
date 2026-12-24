using ProjectManagement.Application.DTOs.ResourcePermissions;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class ResourcePermissionService(
    IResourcePermissionRepository permissionRepository,
    IOrganizationRepository organizationRepository,
    IOrganizationMemberRepository memberRepository,
    ITeamRepository teamRepository,
    IUnitOfWork unitOfWork)
    : IResourcePermissionService
{
    private static readonly string[] AllowedResourceTypes =
    [
        "Project",
        "Team",
        "Task",
        "Board",
        "Sprint",
        "Goal"
    ];

    private static readonly string[] AllowedAccessLevels =
    [
        "Read",
        "Write",
        "Delete"
    ];

    public async Task<ResourcePermissionResponseDto> CreateAsync(
        Guid organizationId,
        CreateResourcePermissionDto dto)
    {
        await EnsureOrganizationExistsAsync(organizationId);

        var resourceType = NormalizeResourceType(dto.ResourceType);
        var accessLevel = NormalizeAccessLevel(dto.AccessLevel);

        await EnsureUserIsActiveMemberAsync(
            organizationId,
            dto.UserId);

        await EnsureTeamExistsAsync(
            organizationId,
            dto.TeamId);

        var exists = await permissionRepository.ExistsAsync(
            organizationId,
            resourceType,
            dto.ResourceId,
            dto.UserId,
            dto.TeamId);

        if (exists)
        {
            throw new InvalidOperationException(
                "This resource permission already exists.");
        }

        var permission = new ResourcePermission
        {
            Id = Guid.NewGuid(),
            OrganizationId = organizationId,
            ResourceType = resourceType,
            ResourceId = dto.ResourceId,
            AccessLevel = accessLevel,
            UserId = dto.UserId,
            TeamId = dto.TeamId
        };

        await permissionRepository.AddAsync(permission);
        await unitOfWork.SaveChangesAsync();

        return MapToResponse(permission);
    }

    public async Task<IReadOnlyList<ResourcePermissionResponseDto>>
        GetAllAsync(Guid organizationId)
    {
        await EnsureOrganizationExistsAsync(organizationId);

        var permissions =
            await permissionRepository.GetByOrganizationIdAsync(
                organizationId);

        return permissions.Select(MapToResponse).ToList();
    }

    public async Task<ResourcePermissionResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid permissionId)
    {
        await EnsureOrganizationExistsAsync(organizationId);

        var permission = await GetPermissionAsync(
            organizationId,
            permissionId);

        return MapToResponse(permission);
    }

    public async Task<ResourcePermissionResponseDto> UpdateAsync(
        Guid organizationId,
        Guid permissionId,
        UpdateResourcePermissionDto dto)
    {
        await EnsureOrganizationExistsAsync(organizationId);

        var permission = await GetPermissionAsync(
            organizationId,
            permissionId);

        permission.AccessLevel = NormalizeAccessLevel(
            dto.AccessLevel);

        await unitOfWork.SaveChangesAsync();

        return MapToResponse(permission);
    }

    public async Task DeleteAsync(
        Guid organizationId,
        Guid permissionId)
    {
        await EnsureOrganizationExistsAsync(organizationId);

        var permission = await GetPermissionAsync(
            organizationId,
            permissionId);

        await permissionRepository.RemoveAsync(permission);
        await unitOfWork.SaveChangesAsync();
    }

    private async Task EnsureOrganizationExistsAsync(
        Guid organizationId)
    {
        var organization = await organizationRepository.GetByIdAsync(
            organizationId);

        if (organization is null)
        {
            throw new KeyNotFoundException("Organization not found.");
        }
    }

    private async Task EnsureUserIsActiveMemberAsync(
        Guid organizationId,
        Guid userId)
    {
        var member = await memberRepository
            .GetByOrganizationAndUserAsync(organizationId, userId);

        if (member is null)
        {
            throw new KeyNotFoundException(
                "Active organization member not found.");
        }
    }

    private async Task EnsureTeamExistsAsync(
        Guid organizationId,
        Guid teamId)
    {
        var team = await teamRepository.GetByIdAndOrganizationAsync(
            organizationId,
            teamId);

        if (team is null ||
            !team.Status.Equals(
                "Active",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new KeyNotFoundException(
                "Active team not found in this organization.");
        }
    }

    private async Task<ResourcePermission> GetPermissionAsync(
        Guid organizationId,
        Guid permissionId)
    {
        var permission =
            await permissionRepository.GetByIdAndOrganizationAsync(
                organizationId,
                permissionId);

        if (permission is null)
        {
            throw new KeyNotFoundException(
                "Resource permission not found.");
        }

        return permission;
    }

    private static string NormalizeResourceType(string value)
    {
        var result = AllowedResourceTypes.FirstOrDefault(
            x => x.Equals(value.Trim(), StringComparison.OrdinalIgnoreCase));

        if (result is null)
        {
            throw new ArgumentException(
                "Unsupported resource type. Allowed types: Project, Team, Task, Board, Sprint, Goal.");
        }

        return result;
    }

    private static string NormalizeAccessLevel(string value)
    {
        var result = AllowedAccessLevels.FirstOrDefault(
            x => x.Equals(value.Trim(), StringComparison.OrdinalIgnoreCase));

        if (result is null)
        {
            throw new ArgumentException(
                "Access level must be Read, Write, or Delete.");
        }

        return result;
    }

    private static ResourcePermissionResponseDto MapToResponse(
        ResourcePermission permission)
    {
        return new ResourcePermissionResponseDto
        {
            Id = permission.Id,
            OrganizationId = permission.OrganizationId,
            ResourceType = permission.ResourceType,
            ResourceId = permission.ResourceId,
            AccessLevel = permission.AccessLevel,
            UserId = permission.UserId,
            TeamId = permission.TeamId
        };
    }
}
