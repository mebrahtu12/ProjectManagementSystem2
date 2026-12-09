using ProjectManagement.Application.DTOs.TaskWatchers;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class TaskWatcherService(
    ITaskWatcherRepository watcherRepository,
    ITaskRepository taskRepository,
    IProjectRepository projectRepository,
    IOrganizationMemberRepository organizationMemberRepository,
    IUnitOfWork unitOfWork) : ITaskWatcherService
{
    public async Task<TaskWatcherResponseDto> AddAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId,
        CreateTaskWatcherDto dto)
    {
        var project = await projectRepository
            .GetByIdAndOrganizationAsync(organizationId, projectId)
            ?? throw new KeyNotFoundException("Project not found.");

        if (project.Status.Equals("Completed", StringComparison.OrdinalIgnoreCase) ||
            project.Status.Equals("Archived", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Watchers cannot be added to a completed or archived project.");
        }

        var task = await taskRepository
            .GetByIdAndProjectAsync(projectId, taskId)
            ?? throw new KeyNotFoundException("Task not found.");

        if (dto.UserId == Guid.Empty)
        {
            throw new ArgumentException("A valid user ID is required.");
        }

        // The watcher must be an active member of this organization.
        var member = await organizationMemberRepository
            .GetByOrganizationAndUserAsync(organizationId, dto.UserId);

        if (member is null)
        {
            throw new InvalidOperationException(
                "The selected user is not an active member of this organization.");
        }

        if (await watcherRepository.ExistsAsync(task.Id, dto.UserId))
        {
            throw new InvalidOperationException(
                "This user is already watching this task.");
        }

        var watcher = new TaskWatcher
        {
            Id = Guid.NewGuid(),
            TaskId = task.Id,
            UserId = dto.UserId
        };

        await watcherRepository.AddAsync(watcher);
        await unitOfWork.SaveChangesAsync();

        return new TaskWatcherResponseDto
        {
            Id = watcher.Id,
            TaskId = watcher.TaskId,
            UserId = watcher.UserId
        };
    }

    public async Task<IReadOnlyList<TaskWatcherResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId)
    {
        var project = await projectRepository
            .GetByIdAndOrganizationAsync(organizationId, projectId)
            ?? throw new KeyNotFoundException("Project not found.");

        var task = await taskRepository
            .GetByIdAndProjectAsync(projectId, taskId)
            ?? throw new KeyNotFoundException("Task not found.");

        var watchers = await watcherRepository.GetByTaskIdAsync(task.Id);

        return watchers.Select(w => new TaskWatcherResponseDto
        {
            Id = w.Id,
            TaskId = w.TaskId,
            UserId = w.UserId
        }).ToList();
    }

    public async Task RemoveAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId,
        Guid userId)
    {
        var project = await projectRepository
            .GetByIdAndOrganizationAsync(organizationId, projectId)
            ?? throw new KeyNotFoundException("Project not found.");

        if (project.Status.Equals("Completed", StringComparison.OrdinalIgnoreCase) ||
            project.Status.Equals("Archived", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Watchers cannot be removed from a completed or archived project.");
        }

        var task = await taskRepository
            .GetByIdAndProjectAsync(projectId, taskId)
            ?? throw new KeyNotFoundException("Task not found.");

        var watcher = await watcherRepository
            .GetByTaskAndUserAsync(task.Id, userId)
            ?? throw new KeyNotFoundException("Task watcher not found.");

        await watcherRepository.RemoveAsync(watcher);
        await unitOfWork.SaveChangesAsync();
    }
}
