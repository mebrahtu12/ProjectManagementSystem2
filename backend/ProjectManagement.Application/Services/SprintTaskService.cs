
using ProjectManagement.Application.DTOs.Sprints;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class SprintTaskService(
    ISprintRepository sprintRepository,
    ISprintTaskRepository sprintTaskRepository,
    ITaskRepository taskRepository,
    IProjectRepository projectRepository,
    IUnitOfWork unitOfWork) : ISprintTaskService
{
    public async Task<SprintTaskResponseDto> AssignAsync(
        Guid organizationId,
        Guid projectId,
        Guid sprintId,
        Guid taskId)
    {
        await EnsureProjectCanBeModifiedAsync(
            organizationId, projectId);

        var sprint = await GetSprintAsync(projectId, sprintId);

        if (sprint.Status == "Completed" ||
            sprint.Status == "Cancelled")
        {
            throw new InvalidOperationException(
                "Tasks cannot be assigned to completed or cancelled sprints.");
        }

        var task = await taskRepository.GetByIdAndProjectAsync(
            projectId, taskId);

        if (task is null)
        {
            throw new KeyNotFoundException(
                "Task was not found in this project.");
        }

        var existing =
            await sprintTaskRepository.GetBySprintAndTaskAsync(
                sprintId, taskId);

        if (existing is not null)
        {
            throw new InvalidOperationException(
                "This task is already assigned to this sprint.");
        }

        if (sprint.Status == "Active" &&
            await sprintTaskRepository
                .IsTaskAssignedToAnotherActiveSprintAsync(
                    taskId, sprintId))
        {
            throw new InvalidOperationException(
                "This task is already assigned to another active sprint.");
        }

        var sprintTask = new SprintTask
        {
            Id = Guid.NewGuid(),
            SprintId = sprintId,
            TaskId = taskId,
            AddedAt = DateTimeOffset.UtcNow
        };

        await sprintTaskRepository.AddAsync(sprintTask);
        await unitOfWork.SaveChangesAsync();

        return MapToResponse(sprintTask);
    }

    public async Task<IReadOnlyList<SprintTaskResponseDto>> GetTasksAsync(
        Guid organizationId,
        Guid projectId,
        Guid sprintId)
    {
        await EnsureProjectExistsAsync(organizationId, projectId);

        await GetSprintAsync(projectId, sprintId);

        var assignments =
            await sprintTaskRepository.GetBySprintIdAsync(sprintId);

        return assignments.Select(MapToResponse).ToList();
    }

    public async Task RemoveAsync(
        Guid organizationId,
        Guid projectId,
        Guid sprintId,
        Guid taskId)
    {
        await EnsureProjectCanBeModifiedAsync(
            organizationId, projectId);

        var sprint = await GetSprintAsync(projectId, sprintId);

        if (sprint.Status == "Completed" ||
            sprint.Status == "Cancelled")
        {
            throw new InvalidOperationException(
                "Tasks cannot be removed from completed or cancelled sprints.");
        }

        var assignment =
            await sprintTaskRepository.GetBySprintAndTaskAsync(
                sprintId, taskId);

        if (assignment is null)
        {
            throw new KeyNotFoundException(
                "The task assignment was not found.");
        }

        await sprintTaskRepository.RemoveAsync(assignment);
        await unitOfWork.SaveChangesAsync();
    }

    private async Task<Sprint> GetSprintAsync(
        Guid projectId,
        Guid sprintId)
    {
        var sprint = await sprintRepository.GetByIdAndProjectAsync(
            projectId, sprintId);

        return sprint ?? throw new KeyNotFoundException(
            "Sprint was not found in this project.");
    }

    private async Task EnsureProjectExistsAsync(
        Guid organizationId,
        Guid projectId)
    {
        var project =
            await projectRepository.GetByIdAndOrganizationAsync(
                organizationId, projectId);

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
                organizationId, projectId);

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
                "This project cannot be modified.");
        }
    }

    private static SprintTaskResponseDto MapToResponse(
        SprintTask sprintTask)
    {
        return new SprintTaskResponseDto
        {
            Id = sprintTask.Id,
            SprintId = sprintTask.SprintId,
            TaskId = sprintTask.TaskId,
            AddedAt = sprintTask.AddedAt
        };
    }
}
