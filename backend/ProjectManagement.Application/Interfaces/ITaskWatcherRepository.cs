using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface ITaskWatcherRepository
{
    Task AddAsync(TaskWatcher watcher);

    Task<IReadOnlyList<TaskWatcher>> GetByTaskIdAsync(
        Guid taskId);

    Task<TaskWatcher?> GetByTaskAndUserAsync(
        Guid taskId,
        Guid userId);

    Task<bool> ExistsAsync(
        Guid taskId,
        Guid userId);

    Task RemoveAsync(TaskWatcher watcher);
}
