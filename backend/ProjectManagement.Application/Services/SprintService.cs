
using ProjectManagement.Application.DTOs.Sprints;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class SprintService(
    ISprintRepository sprintRepository,
    IProjectRepository projectRepository,
    ISettingsRepository settingsRepository,
    IUnitOfWork unitOfWork) : ISprintService
{
    private static readonly string[] AllowedStatuses =
    [
        "Planned",
        "Active",
        "Completed",
        "Cancelled"
    ];

    public async Task<SprintResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        CreateSprintDto dto)
    {
        await EnsureProjectExistsAsync(organizationId, projectId);
        // Workspace default sprint length applies when no end date is sent.
        var endDate = dto.EndDate;
        if (endDate is null)
        {
            var settings = await settingsRepository
                .GetOrganizationSettingsAsync(organizationId);
            var lengthDays = settings?.DefaultSprintLengthDays ?? 14;
            endDate = dto.StartDate.AddDays(Math.Max(1, lengthDays) - 1);
        }
        ValidateDates(dto.StartDate, endDate.Value);

        if (await sprintRepository.ExistsByNameAsync(
            projectId, dto.Name))
        {
            throw new InvalidOperationException(
                "A sprint with this name already exists in this project.");
        }

        var sprint = new Sprint
        {
            Id = Guid.NewGuid(),
            ProjectId = projectId,
            Name = dto.Name.Trim(),
            Goal = dto.Goal?.Trim() ?? string.Empty,
            StartDate = dto.StartDate,
            EndDate = endDate.Value,
            Status = "Planned"
        };

        await sprintRepository.AddAsync(sprint);
        await unitOfWork.SaveChangesAsync();

        return MapToResponse(sprint);
    }

    public async Task<IReadOnlyList<SprintResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId)
    {
        await EnsureProjectExistsAsync(organizationId, projectId);

        var sprints =
            await sprintRepository.GetByProjectIdAsync(projectId);

        return sprints.Select(MapToResponse).ToList();
    }

    public async Task<SprintResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid sprintId)
    {
        await EnsureProjectExistsAsync(organizationId, projectId);

        var sprint = await GetSprintAsync(projectId, sprintId);

        return MapToResponse(sprint);
    }

    public async Task<SprintResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid sprintId,
        UpdateSprintDto dto)
    {
        await EnsureProjectExistsAsync(organizationId, projectId);

        var sprint = await GetSprintAsync(projectId, sprintId);

        if (sprint.Status == "Completed" ||
            sprint.Status == "Cancelled")
        {
            throw new InvalidOperationException(
                "Completed or cancelled sprints cannot be edited.");
        }

        ValidateDates(dto.StartDate, dto.EndDate);

        if (await sprintRepository.ExistsByNameAsync(
            projectId, dto.Name, sprintId))
        {
            throw new InvalidOperationException(
                "Another sprint already uses this name.");
        }

        sprint.Name = dto.Name.Trim();
        sprint.Goal = dto.Goal?.Trim() ?? string.Empty;
        sprint.StartDate = dto.StartDate;
        sprint.EndDate = dto.EndDate;

        await unitOfWork.SaveChangesAsync();

        return MapToResponse(sprint);
    }

    public async Task<SprintResponseDto> UpdateStatusAsync(
        Guid organizationId,
        Guid projectId,
        Guid sprintId,
        UpdateSprintStatusDto dto)
    {
        await EnsureProjectExistsAsync(organizationId, projectId);

        var sprint = await GetSprintAsync(projectId, sprintId);

        if (!AllowedStatuses.Contains(dto.Status))
        {
            throw new InvalidOperationException(
                "Invalid sprint status.");
        }

        if (sprint.Status == "Completed" ||
            sprint.Status == "Cancelled")
        {
            throw new InvalidOperationException(
                "A completed or cancelled sprint cannot change status.");
        }

        sprint.Status = dto.Status;

        await unitOfWork.SaveChangesAsync();

        return MapToResponse(sprint);
    }

    public async Task DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid sprintId)
    {
        await EnsureProjectExistsAsync(organizationId, projectId);

        var sprint = await GetSprintAsync(projectId, sprintId);

        if (await sprintRepository.HasTasksAsync(sprintId))
        {
            throw new InvalidOperationException(
                "Remove the sprint's task assignments before deleting it.");
        }

        await sprintRepository.RemoveAsync(sprint);
        await unitOfWork.SaveChangesAsync();
    }


    private async Task EnsureProjectExistsAsync(
        Guid organizationId,
        Guid projectId)
    {
        var project =
            await projectRepository.GetByIdAndOrganizationAsync(
                organizationId,
                projectId);

        if (project is null)
        {
            throw new KeyNotFoundException("Project was not found.");
        }
    }

   private async Task EnsureProjectCanBeModifiedAsync(
        Guid organizationId,
        Guid projectId)
    {
        var project =
            await projectRepository.GetByIdAndOrganizationAsync(
                organizationId,
                projectId);

        if (project is null)
        {
            throw new KeyNotFoundException("Project was not found.");
        }

        if (project.Status.Equals(
                "Completed",
                StringComparison.OrdinalIgnoreCase) ||
            project.Status.Equals(
                "Archived",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Sprints cannot be modified in completed or archived projects.");
        }
    }


    private async Task<Sprint> GetSprintAsync(
        Guid projectId,
        Guid sprintId)
    {
        var sprint = await sprintRepository.GetByIdAndProjectAsync(
            projectId,
            sprintId);

        return sprint ?? throw new KeyNotFoundException(
            "Sprint was not found.");
    }

    private static void ValidateDates(
        DateOnly startDate,
        DateOnly endDate)
    {
        if (startDate > endDate)
        {
            throw new InvalidOperationException(
                "Sprint start date cannot be later than its end date.");
        }
    }

    private static SprintResponseDto MapToResponse(Sprint sprint)
    {
        return new SprintResponseDto
        {
            Id = sprint.Id,
            ProjectId = sprint.ProjectId,
            Name = sprint.Name,
            Goal = sprint.Goal,
            Status = sprint.Status,
            StartDate = sprint.StartDate,
            EndDate = sprint.EndDate
        };
    }
}
