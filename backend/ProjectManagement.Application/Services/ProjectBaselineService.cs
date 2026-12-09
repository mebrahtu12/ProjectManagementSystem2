using ProjectManagement.Application.DTOs.BaselineItems;
using ProjectManagement.Application.DTOs.ProjectBaselines;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class ProjectBaselineService(
    IProjectBaselineRepository baselineRepository,
    IBaselineItemRepository baselineItemRepository,
    IProjectRepository projectRepository,
    ITaskRepository taskRepository,
    IUnitOfWork unitOfWork) : IProjectBaselineService
{
    public async Task<ProjectBaselineResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        Guid userId,
        CreateProjectBaselineDto dto)
    {
        var project = await GetProjectAsync(organizationId, projectId);

        if (project.Status.Equals(
                "Archived",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Cannot create a baseline for an archived project.");
        }

        var baseline = new ProjectBaseline
        {
            Id = Guid.NewGuid(),
            ProjectId = projectId,
            Name = dto.Name.Trim(),
            CreatedById = userId,
            CapturedAt = DateTimeOffset.UtcNow
        };

        await baselineRepository.AddAsync(baseline);

        // Get all current tasks belonging to this project.
        var tasks = await taskRepository.GetByProjectIdAsync(projectId);

        // Capture the current task schedule and effort.
        var baselineItems = tasks.Select(task => new BaselineItem
        {
            Id = Guid.NewGuid(),
            BaselineId = baseline.Id,
            TaskId = task.Id,
            PlannedStart = task.StartDate,
            PlannedEnd = task.DueDate,
            PlannedEffort = task.Estimate
        }).ToList();

        if (baselineItems.Count > 0)
        {
            await baselineItemRepository.AddRangeAsync(baselineItems);
        }

        // Save the baseline and its items together.
        await unitOfWork.SaveChangesAsync();

        return MapToResponse(baseline);
    }

    public async Task<IReadOnlyList<ProjectBaselineResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId)
    {
        await GetProjectAsync(organizationId, projectId);

        var baselines =
            await baselineRepository.GetByProjectIdAsync(projectId);

        return baselines.Select(MapToResponse).ToList();
    }

    public async Task<ProjectBaselineResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid baselineId)
    {
        await GetProjectAsync(organizationId, projectId);

        var baseline =
            await GetBaselineAsync(projectId, baselineId);

        return MapToResponse(baseline);
    }

    public async Task<IReadOnlyList<BaselineItemResponseDto>> GetItemsAsync(
        Guid organizationId,
        Guid projectId,
        Guid baselineId)
    {
        await GetProjectAsync(organizationId, projectId);

        await GetBaselineAsync(projectId, baselineId);

        var items =
            await baselineItemRepository.GetByBaselineIdAsync(baselineId);

        return items.Select(item => new BaselineItemResponseDto
        {
            Id = item.Id,
            BaselineId = item.BaselineId,
            TaskId = item.TaskId,
            PlannedStart = item.PlannedStart,
            PlannedEnd = item.PlannedEnd,
            PlannedEffort = item.PlannedEffort
        }).ToList();
    }

    public async Task<ProjectBaselineResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid baselineId,
        UpdateProjectBaselineDto dto)
    {
        await GetProjectAsync(organizationId, projectId);

        var baseline =
            await GetBaselineAsync(projectId, baselineId);

        baseline.Name = dto.Name.Trim();

        await unitOfWork.SaveChangesAsync();

        return MapToResponse(baseline);
    }

    public async Task DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid baselineId)
    {
        await GetProjectAsync(organizationId, projectId);

        var baseline =
            await GetBaselineAsync(projectId, baselineId);

        await baselineItemRepository.RemoveByBaselineIdAsync(
            baselineId);

        await baselineRepository.RemoveAsync(baseline);

        await unitOfWork.SaveChangesAsync();
    }

    private async Task<ProjectBaseline> GetBaselineAsync(
        Guid projectId,
        Guid baselineId)
    {
        var baseline =
            await baselineRepository.GetByIdAndProjectAsync(
                projectId,
                baselineId);

        if (baseline is null)
        {
            throw new KeyNotFoundException(
                "Project baseline not found.");
        }

        return baseline;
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

    private static ProjectBaselineResponseDto MapToResponse(
        ProjectBaseline baseline)
    {
        return new ProjectBaselineResponseDto
        {
            Id = baseline.Id,
            ProjectId = baseline.ProjectId,
            Name = baseline.Name,
            CreatedById = baseline.CreatedById,
            CapturedAt = baseline.CapturedAt
        };
    }
}
