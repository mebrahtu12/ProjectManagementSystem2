using ProjectManagement.Application.DTOs.ProjectRetrospectives;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class ProjectRetrospectiveService(
    IProjectRetrospectiveRepository retrospectiveRepository,
    IProjectRepository projectRepository,
    ISprintRepository sprintRepository,
    IUnitOfWork unitOfWork)
    : IProjectRetrospectiveService
{
    public async Task<ProjectRetrospectiveResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        CreateProjectRetrospectiveDto dto)
    {
        var project = await GetProjectAsync(organizationId, projectId);

        EnsureProjectCanBeModified(project.Status);

        var sprint = await sprintRepository.GetByIdAndProjectAsync(
            projectId,
            dto.SprintId);

        if (sprint is null)
        {
            throw new KeyNotFoundException(
                "The specified sprint was not found in this project.");
        }

        var retrospective = new ProjectRetrospective
        {
            Id = Guid.NewGuid(),
            ProjectId = projectId,
            SprintId = dto.SprintId,
            Title = dto.Title.Trim(),
            Notes = dto.Notes?.Trim() ?? string.Empty,
            HeldAt = dto.HeldAt
        };

        await retrospectiveRepository.AddAsync(retrospective);
        await unitOfWork.SaveChangesAsync();

        return MapToResponse(retrospective);
    }

    public async Task<IReadOnlyList<ProjectRetrospectiveResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId)
    {
        await GetProjectAsync(organizationId, projectId);

        var retrospectives =
            await retrospectiveRepository.GetByProjectIdAsync(projectId);

        return retrospectives.Select(MapToResponse).ToList();
    }

    public async Task<ProjectRetrospectiveResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid retrospectiveId)
    {
        await GetProjectAsync(organizationId, projectId);

        var retrospective =
            await retrospectiveRepository.GetByIdAndProjectAsync(
                projectId,
                retrospectiveId);

        if (retrospective is null)
        {
            throw new KeyNotFoundException(
                "Project retrospective not found.");
        }

        return MapToResponse(retrospective);
    }

    public async Task<ProjectRetrospectiveResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid retrospectiveId,
        UpdateProjectRetrospectiveDto dto)
    {
        var project = await GetProjectAsync(organizationId, projectId);

        EnsureProjectCanBeModified(project.Status);

        var retrospective =
            await retrospectiveRepository.GetByIdAndProjectAsync(
                projectId,
                retrospectiveId);

        if (retrospective is null)
        {
            throw new KeyNotFoundException(
                "Project retrospective not found.");
        }

        if (dto.Title is not null)
        {
            retrospective.Title = dto.Title.Trim();
        }

        if (dto.Notes is not null)
        {
            retrospective.Notes = dto.Notes.Trim();
        }

        if (dto.HeldAt.HasValue)
        {
            retrospective.HeldAt = dto.HeldAt.Value;
        }

        await unitOfWork.SaveChangesAsync();

        return MapToResponse(retrospective);
    }

    public async Task DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid retrospectiveId)
    {
        var project = await GetProjectAsync(organizationId, projectId);

        EnsureProjectCanBeModified(project.Status);

        var retrospective =
            await retrospectiveRepository.GetByIdAndProjectAsync(
                projectId,
                retrospectiveId);

        if (retrospective is null)
        {
            throw new KeyNotFoundException(
                "Project retrospective not found.");
        }

        await retrospectiveRepository.RemoveAsync(retrospective);
        await unitOfWork.SaveChangesAsync();
    }

    private async Task<Project> GetProjectAsync(
        Guid organizationId,
        Guid projectId)
    {
        var project =
            await projectRepository.GetByIdAndOrganizationAsync(
                organizationId,
                projectId);

        if (project is null)
        {
            throw new KeyNotFoundException("Project not found.");
        }

        return project;
    }

    private static void EnsureProjectCanBeModified(string status)
    {
        if (status.Equals("Completed", StringComparison.OrdinalIgnoreCase) ||
            status.Equals("Archived", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Retrospectives cannot be modified in completed or archived projects.");
        }
    }

    private static ProjectRetrospectiveResponseDto MapToResponse(
        ProjectRetrospective retrospective)
    {
        return new ProjectRetrospectiveResponseDto
        {
            Id = retrospective.Id,
            ProjectId = retrospective.ProjectId,
            SprintId = retrospective.SprintId,
            Title = retrospective.Title,
            Notes = retrospective.Notes,
            HeldAt = retrospective.HeldAt
        };
    }
}
