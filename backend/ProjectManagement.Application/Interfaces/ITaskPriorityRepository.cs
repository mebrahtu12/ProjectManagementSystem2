using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface ITaskPriorityRepository
{
    Task AddAsync(TaskPriority priority);

    Task<IReadOnlyList<TaskPriority>> GetByProjectIdAsync(
        Guid projectId);

    Task<TaskPriority?> GetByIdAndProjectAsync(
        Guid projectId,
        Guid priorityId);

    Task<bool> ExistsByNameAsync(
        Guid projectId,
        string name,
        Guid? excludePriorityId = null);

    Task<bool> IsUsedByTasksAsync(Guid priorityId);

    Task RemoveAsync(TaskPriority priority);
}
