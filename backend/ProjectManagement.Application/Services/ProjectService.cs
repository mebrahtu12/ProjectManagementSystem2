
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.DTOs.Projects;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class ProjectService(
    IProjectRepository projectRepository,
    IOrganizationRepository organizationRepository,
    IOrganizationMemberRepository organizationMemberRepository,
    IProjectMemberRepository projectMemberRepository,
    IRoleRepository roleRepository,
    IMemberRoleRepository memberRoleRepository,
    ISettingsRepository settingsRepository,
    IUnitOfWork unitOfWork) : IProjectService
{
    public async Task<ProjectResponseDto> CreateAsync(
        Guid organizationId,
        Guid ownerId,
        CreateProjectDto dto)
    {
        var organization =
            await organizationRepository.GetByIdAsync(organizationId);

        if (organization == null)
            throw new KeyNotFoundException("Organization not found.");

        var membership =
            await organizationMemberRepository
                .GetByOrganizationAndUserAsync(organizationId, ownerId);

        if (membership == null)
            throw new UnauthorizedAccessException(
                "You must be an active organization member to create a project.");

        ValidateDates(dto.StartDate, dto.DueDate, dto.EndDate);

        var key = dto.Key.Trim().ToUpperInvariant();

        if (await projectRepository.ExistsByKeyAsync(organizationId, key))
            throw new InvalidOperationException(
                "A project with this key already exists in the organization.");

        var project = new Project
        {
            OrganizationId = organizationId,
            Name = dto.Name.Trim(),
            Key = key,
            Status = "Active",
            StartDate = dto.StartDate,
            DueDate = dto.DueDate,
            EndDate = dto.EndDate,
            OwnerId = ownerId
        };

        await projectRepository.AddAsync(project);
        await settingsRepository.ApplyProjectDefaultsAsync(organizationId, project.Id);
        await unitOfWork.SaveChangesAsync(); 

        return MapToResponse(project);
    }

    public async Task<IReadOnlyList<ProjectResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid requestingUserId)
    {
        var projects =
            await projectRepository.GetByOrganizationIdAsync(organizationId);

        // Owner/Admin see every project. ProjectManager, TeamLead,
        // and Member see only projects they are assigned to.
        if (!await IsOwnerOrAdminAsync(organizationId, requestingUserId))
        {
            var assignments =
                await projectMemberRepository.GetByUserIdAsync(requestingUserId);

            var assignedProjectIds = assignments
                .Select(assignment => assignment.ProjectId)
                .ToHashSet();

            projects = projects
                .Where(project =>
                    assignedProjectIds.Contains(project.Id) ||
                    project.OwnerId == requestingUserId)
                .ToList();
        }

        return projects.Select(MapToResponse).ToList();
    }

    private async Task<bool> IsOwnerOrAdminAsync(
        Guid organizationId,
        Guid userId)
    {
        var membership = await organizationMemberRepository
            .GetByOrganizationAndUserAsync(organizationId, userId);

        if (membership is null)
            return false;

        var roles = await roleRepository
            .GetByOrganizationIdAsync(organizationId);

        var privilegedRoleIds = roles
            .Where(role =>
                role.Name == RoleNames.Owner ||
                role.Name == RoleNames.Admin)
            .Select(role => role.Id)
            .ToHashSet();

        var assignments = await memberRoleRepository
            .GetByOrganizationMemberIdAsync(membership.Id);

        return assignments.Any(
            assignment => privilegedRoleIds.Contains(assignment.RoleId));
    }

    public async Task<ProjectResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid requestingUserId)
    {
        var project =
            await projectRepository.GetByIdAndOrganizationAsync(
                organizationId, projectId);

        if (project == null)
            throw new KeyNotFoundException("Project not found.");

        if (!await IsOwnerOrAdminAsync(organizationId, requestingUserId) &&
            project.OwnerId != requestingUserId &&
            await projectMemberRepository.GetByProjectAndUserAsync(
                projectId, requestingUserId) is null)
        {
            throw new KeyNotFoundException("Project not found.");
        }

        return MapToResponse(project);
    }

    public async Task<ProjectResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid requestingUserId,
        UpdateProjectDto dto)
    {
        if (!await IsOwnerOrAdminAsync(organizationId, requestingUserId))
            throw new UnauthorizedAccessException(
                "Only the Owner or Admin can edit project details and dates.");

        var project =
            await projectRepository.GetByIdAndOrganizationAsync(
                organizationId, projectId);

        if (project == null)
            throw new KeyNotFoundException("Project not found.");

        if (project.Status == "Archived")
            throw new InvalidOperationException(
                "Archived projects cannot be updated.");

        ValidateDates(dto.StartDate, dto.DueDate, dto.EndDate);

        var key = dto.Key.Trim().ToUpperInvariant();

        if (await projectRepository.ExistsByKeyAsync(
            organizationId, key, projectId))
        {
            throw new InvalidOperationException(
                "Another project already uses this key.");
        }

        var allowedStatuses = new[]
        {
            "Active",
            "OnHold",
            "Completed"
        };

        if (!allowedStatuses.Contains(dto.Status, StringComparer.OrdinalIgnoreCase))
            throw new ArgumentException("Invalid project status.");

        project.Name = dto.Name.Trim();
        project.Key = key;
        project.Status = dto.Status;
        project.StartDate = dto.StartDate;
        project.DueDate = dto.DueDate;
        project.EndDate = dto.EndDate;

        await unitOfWork.SaveChangesAsync();

        return MapToResponse(project);
    }

    public async Task ArchiveAsync(
        Guid organizationId,
        Guid projectId,
        Guid requestingUserId)
    {
        if (!await IsOwnerOrAdminAsync(organizationId, requestingUserId))
            throw new UnauthorizedAccessException(
                "Only the Owner or Admin can archive a project.");

        var project =
            await projectRepository.GetByIdAndOrganizationAsync(
                organizationId, projectId);

        if (project == null)
            throw new KeyNotFoundException("Project not found.");

        if (project.Status == "Archived")
            throw new InvalidOperationException(
                "Project is already archived.");

        project.Status = "Archived";

        await unitOfWork.SaveChangesAsync();
    }
    public async Task<ProjectResponseDto> RestoreAsync(
        Guid organizationId,
        Guid projectId,
        Guid requestingUserId)
    {
        if (!await IsOwnerOrAdminAsync(organizationId, requestingUserId))
            throw new UnauthorizedAccessException(
                "Only the Owner or Admin can unarchive a project.");

        var project =
        await projectRepository.GetByIdAndOrganizationAsync(
            organizationId, projectId);

    if (project == null)
        throw new KeyNotFoundException("Project not found.");

    if (project.Status == "Archived")
    {
        project.Status = "Active";
        await unitOfWork.SaveChangesAsync();
    }

    return MapToResponse(project);
}
    private static void ValidateDates(
        DateOnly startDate,
        DateOnly dueDate,
        DateOnly endDate)
    {
        if (dueDate < startDate)
            throw new ArgumentException(
                "Due date cannot be earlier than the start date.");

        if (endDate < startDate)
            throw new ArgumentException(
                "End date cannot be earlier than the start date.");
    }

    private static ProjectResponseDto MapToResponse(Project project)
    {
        return new ProjectResponseDto
        {
            Id = project.Id,
            OrganizationId = project.OrganizationId,
            Name = project.Name,
            Key = project.Key,
            Status = project.Status,
            StartDate = project.StartDate,
            DueDate = project.DueDate,
            EndDate = project.EndDate,
            OwnerId = project.OwnerId
        };
    }
}
