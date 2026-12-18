
using ProjectManagement.Application.DTOs.Projects;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class ProjectService(
    IProjectRepository projectRepository,
    IOrganizationRepository organizationRepository,
    IOrganizationMemberRepository organizationMemberRepository,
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
        await unitOfWork.SaveChangesAsync();

        return MapToResponse(project);
    }

    public async Task<IReadOnlyList<ProjectResponseDto>> GetAllAsync(
        Guid organizationId)
    {
        var projects =
            await projectRepository.GetByOrganizationIdAsync(organizationId);

        return projects.Select(MapToResponse).ToList();
    }

    public async Task<ProjectResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid projectId)
    {
        var project =
            await projectRepository.GetByIdAndOrganizationAsync(
                organizationId, projectId);

        if (project == null)
            throw new KeyNotFoundException("Project not found.");

        return MapToResponse(project);
    }

    public async Task<ProjectResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        UpdateProjectDto dto)
    {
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
        Guid projectId)
    {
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
    Guid projectId)
{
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
