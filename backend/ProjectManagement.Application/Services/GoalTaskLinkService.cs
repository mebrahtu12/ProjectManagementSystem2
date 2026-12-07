using ProjectManagement.Application.DTOs.GoalTaskLinks;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class GoalTaskLinkService(
    IGoalTaskLinkRepository linkRepository,
    IProjectRepository projectRepository,
    IProjectGoalRepository goalRepository,
    ITaskRepository taskRepository,
    IUnitOfWork unitOfWork)
    : IGoalTaskLinkService
{
    public async Task<GoalTaskLinkResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        CreateGoalTaskLinkDto dto)
    {
        await EnsureProjectCanBeModifiedAsync(
            organizationId,
            projectId);

        await EnsureGoalAndTaskExistAsync(
            projectId,
            dto.GoalId,
            dto.TaskId);

        var existing = await linkRepository.GetByGoalAndTaskAsync(
            dto.GoalId,
            dto.TaskId);

        if (existing is not null)
        {
            throw new InvalidOperationException(
                "This task is already linked to this goal.");
        }

        var link = new GoalTaskLink
        {
            Id = Guid.NewGuid(),
            GoalId = dto.GoalId,
            TaskId = dto.TaskId,
            Weight = dto.Weight
        };

        await linkRepository.AddAsync(link);
        await unitOfWork.SaveChangesAsync();

        return MapToResponse(link);
    }

    public async Task<IReadOnlyList<GoalTaskLinkResponseDto>> GetByGoalAsync(
        Guid organizationId,
        Guid projectId,
        Guid goalId)
    {
        await EnsureProjectExistsAsync(organizationId, projectId);

        var goal = await goalRepository.GetByIdAndProjectAsync(
            projectId,
            goalId);

        if (goal is null)
        {
            throw new KeyNotFoundException("Project goal not found.");
        }

        var links = await linkRepository.GetByGoalIdAsync(goalId);

        return links.Select(MapToResponse).ToList();
    }

    public async Task<GoalTaskLinkResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid goalId,
        Guid linkId,
        UpdateGoalTaskLinkDto dto)
    {
        await EnsureProjectCanBeModifiedAsync(
            organizationId,
            projectId);

        var goal = await goalRepository.GetByIdAndProjectAsync(
            projectId,
            goalId);

        if (goal is null)
        {
            throw new KeyNotFoundException("Project goal not found.");
        }

        var link = await linkRepository.GetByIdAndGoalAsync(
            goalId,
            linkId);

        if (link is null)
        {
            throw new KeyNotFoundException("Goal task link not found.");
        }

        link.Weight = dto.Weight;

        await unitOfWork.SaveChangesAsync();

        return MapToResponse(link);
    }

    public async Task DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid goalId,
        Guid linkId)
    {
        await EnsureProjectCanBeModifiedAsync(
            organizationId,
            projectId);

        var goal = await goalRepository.GetByIdAndProjectAsync(
            projectId,
            goalId);

        if (goal is null)
        {
            throw new KeyNotFoundException("Project goal not found.");
        }

        var link = await linkRepository.GetByIdAndGoalAsync(
            goalId,
            linkId);

        if (link is null)
        {
            throw new KeyNotFoundException("Goal task link not found.");
        }

        await linkRepository.RemoveAsync(link);
        await unitOfWork.SaveChangesAsync();
    }

    private async Task EnsureGoalAndTaskExistAsync(
        Guid projectId,
        Guid goalId,
        Guid taskId)
    {
        var goal = await goalRepository.GetByIdAndProjectAsync(
            projectId,
            goalId);

        if (goal is null)
        {
            throw new KeyNotFoundException("Project goal not found.");
        }

        var task = await taskRepository.GetByIdAndProjectAsync(
            projectId,
            taskId);

        if (task is null)
        {
            throw new KeyNotFoundException("Task not found.");
        }
    }

    private async Task EnsureProjectExistsAsync(
        Guid organizationId,
        Guid projectId)
    {
        var project = await projectRepository.GetByIdAndOrganizationAsync(
            organizationId,
            projectId);

        if (project is null)
        {
            throw new KeyNotFoundException("Project not found.");
        }
    }

    private async Task EnsureProjectCanBeModifiedAsync(
        Guid organizationId,
        Guid projectId)
    {
        var project = await projectRepository.GetByIdAndOrganizationAsync(
            organizationId,
            projectId);

        if (project is null)
        {
            throw new KeyNotFoundException("Project not found.");
        }

        if (project.Status.Equals(
                "Completed",
                StringComparison.OrdinalIgnoreCase) ||
            project.Status.Equals(
                "Archived",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Goal task links cannot be modified in completed or archived projects.");
        }
    }

    private static GoalTaskLinkResponseDto MapToResponse(
        GoalTaskLink link)
    {
        return new GoalTaskLinkResponseDto
        {
            Id = link.Id,
            GoalId = link.GoalId,
            TaskId = link.TaskId,
            Weight = link.Weight
        };
    }
}
