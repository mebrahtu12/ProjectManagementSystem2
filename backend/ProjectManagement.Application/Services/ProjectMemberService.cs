
using ProjectManagement.Application.DTOs.ProjectMembers;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class ProjectMemberService(
    IProjectMemberRepository projectMemberRepository,
    IProjectRepository projectRepository,
    IOrganizationMemberRepository organizationMemberRepository,
    IUserRepository userRepository,
    IOrganizationAuthorizationService authorizationService,
    IUnitOfWork unitOfWork) : IProjectMemberService
{
    public async Task<IReadOnlyList<ProjectMemberResponseDto>>
        GetMembersAsync(Guid organizationId, Guid projectId)
    {
        await GetProjectOrThrow(organizationId, projectId);

        var members =
            await projectMemberRepository.GetByProjectIdAsync(projectId);

        var responses = new List<ProjectMemberResponseDto>();

        foreach (var member in members)
        {
            var user = await userRepository.GetByIdAsync(member.UserId);

            if (user == null)
                continue;

            responses.Add(MapToResponse(member, user));
        }

        return responses;
    }

    public async Task<ProjectMemberResponseDto> AddMemberAsync(
        Guid organizationId,
        Guid projectId,
        Guid requesterId,
        AddProjectMemberDto dto)
    {
        var project = await GetProjectOrThrow(organizationId, projectId);

        var isOrganizationAdmin =
            await EnsureCanManageProjectMembersAsync(
                organizationId,
                projectId,
                requesterId);

        // A ProjectManager adds TeamLeads/Members only;
        // Owner/Admin assign ProjectManager.
        if (!isOrganizationAdmin &&
            ProjectRoleNames.Normalize(dto.Role) ==
                ProjectRoleNames.ProjectManager)
        {
            throw new UnauthorizedAccessException(
                "Only the Owner or Admin can assign Project Manager.");
        }

        if (project.Status == "Archived")
            throw new InvalidOperationException(
                "Cannot add members to an archived project.");

        var user = await userRepository.GetByEmailAsync(
            dto.Email.Trim().ToLower());

        if (user == null)
            throw new KeyNotFoundException(
                "No user account exists with this email.");

        var organizationMember =
            await organizationMemberRepository.GetByOrganizationAndUserAsync(
                organizationId, user.Id);

        if (organizationMember == null)
            throw new InvalidOperationException(
                "This user is not an active member of the organization.");

        var existing =
            await projectMemberRepository.GetByProjectAndUserAsync(
                projectId, user.Id);

        if (existing != null)
            throw new InvalidOperationException(
                "This user is already assigned to the project.");

        var member = new ProjectMember
        {
            ProjectId = projectId,
            UserId = user.Id,
            Role = ProjectRoleNames.Normalize(dto.Role),
            JoinedAt = DateTimeOffset.UtcNow
        };

        await projectMemberRepository.AddAsync(member);
        await unitOfWork.SaveChangesAsync();

        return MapToResponse(member, user);
    }

    public async Task<ProjectMemberResponseDto> UpdateMemberAsync(
        Guid organizationId,
        Guid projectId,
        Guid memberId,
        Guid requesterId,
        UpdateProjectMemberDto dto)
    {
        var project = await GetProjectOrThrow(organizationId, projectId);

        if (project.Status == "Archived")
            throw new InvalidOperationException(
                "Cannot update members of an archived project.");

        var isOrganizationAdmin =
            await EnsureCanManageProjectMembersAsync(
                organizationId,
                projectId,
                requesterId);

        var member =
            await projectMemberRepository.GetByIdAndProjectAsync(
                projectId, memberId);

        if (member == null)
            throw new KeyNotFoundException(
                "Project member not found.");

        var newRole = ProjectRoleNames.Normalize(dto.Role);
        var currentRole = NormalizeStoredProjectRole(member.Role);

        if (!isOrganizationAdmin &&
            (currentRole == ProjectRoleNames.ProjectManager ||
             newRole == ProjectRoleNames.ProjectManager))
        {
            throw new UnauthorizedAccessException(
                "Only the Owner or Admin can manage Project Managers.");
        }

        member.Role = newRole;

        await unitOfWork.SaveChangesAsync();

        var user = await userRepository.GetByIdAsync(member.UserId);

        if (user == null)
            throw new KeyNotFoundException("User not found.");

        return MapToResponse(member, user);
    }

    public async Task RemoveMemberAsync(
        Guid organizationId,
        Guid projectId,
        Guid memberId,
        Guid requesterId)
    {
        var project = await GetProjectOrThrow(organizationId, projectId);

        if (project.Status == "Archived")
            throw new InvalidOperationException(
                "Cannot remove members from an archived project.");

        var isOrganizationAdmin =
            await EnsureCanManageProjectMembersAsync(
                organizationId,
                projectId,
                requesterId);

        var member =
            await projectMemberRepository.GetByIdAndProjectAsync(
                projectId, memberId);

        if (member == null)
            throw new KeyNotFoundException(
                "Project member not found.");

        if (member.UserId == project.OwnerId)
            throw new InvalidOperationException(
                "The project owner cannot be removed from the project.");

        if (!isOrganizationAdmin &&
            NormalizeStoredProjectRole(member.Role) ==
                ProjectRoleNames.ProjectManager)
        {
            throw new UnauthorizedAccessException(
                "Only the Owner or Admin can remove a Project Manager.");
        }

        await projectMemberRepository.RemoveAsync(member);
        await unitOfWork.SaveChangesAsync();
    }

    private async Task<bool> EnsureCanManageProjectMembersAsync(
        Guid organizationId,
        Guid projectId,
        Guid requesterId)
    {
        var isOrganizationAdmin =
            await authorizationService.HasOrganizationRoleAsync(
                organizationId,
                requesterId,
                RoleNames.Owner,
                RoleNames.Admin);

        if (isOrganizationAdmin)
        {
            var hasManagePermission =
                await authorizationService.HasPermissionAsync(
                    organizationId,
                    requesterId,
                    PermissionCodes.ProjectsManage);

            if (hasManagePermission)
                return true;
        }

        var requester =
            await projectMemberRepository.GetByProjectAndUserAsync(
                projectId, requesterId);

        if (requester != null &&
            NormalizeStoredProjectRole(requester.Role) ==
                ProjectRoleNames.ProjectManager)
        {
            return false;
        }

        throw new UnauthorizedAccessException(
            "Only Project Managers or authorized organization administrators can manage project members.");
    }

    private async Task EnsureAnotherProjectManagerRemains(
        Guid projectId)
    {
        var members =
            await projectMemberRepository.GetByProjectIdAsync(projectId);

        var projectManagerCount = members.Count(member =>
            NormalizeStoredProjectRole(member.Role) ==
                ProjectRoleNames.ProjectManager);

        if (projectManagerCount <= 1)
        {
            throw new InvalidOperationException(
                "The last Project Manager cannot be demoted or removed. " +
                "Appoint another Project Manager first.");
        }
    }

    private static string NormalizeStoredProjectRole(string? role)
    {
        if (string.IsNullOrWhiteSpace(role))
            return string.Empty;

        return role.Trim().ToUpperInvariant() switch
        {
            "PROJECTMANAGER" or "MANAGER" =>
                ProjectRoleNames.ProjectManager,

            "TEAMLEAD" =>
                ProjectRoleNames.TeamLead,

            "MEMBER" or "VIEWER" =>
                ProjectRoleNames.Member,

            _ => string.Empty
        };
    }

    private async Task<Project> GetProjectOrThrow(
        Guid organizationId,
        Guid projectId)
    {
        var project =
            await projectRepository.GetByIdAndOrganizationAsync(
                organizationId, projectId);

        if (project == null)
            throw new KeyNotFoundException("Project not found.");

        return project;
    }

    private static ProjectMemberResponseDto MapToResponse(
        ProjectMember member,
        User user)
    {
        return new ProjectMemberResponseDto
        {
            Id = member.Id,
            ProjectId = member.ProjectId,
            UserId = member.UserId,
            FullName = user.FullName,
            Email = user.Email,
            Role = member.Role,
            JoinedAt = member.JoinedAt
        };
    }
}
