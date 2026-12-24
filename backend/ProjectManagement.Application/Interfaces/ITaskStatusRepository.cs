using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface ITaskStatusRepository
{
    Task AddAsync(taskStatus status);

    Task<IReadOnlyList<taskStatus>> GetByProjectIdAsync(
        Guid projectId);

    Task<IReadOnlyList<taskStatus>> GetTrackedByProjectIdAsync(
        Guid projectId);

    Task<taskStatus?> GetByIdAndProjectAsync(
        Guid projectId,
        Guid statusId);
    Task<bool> ExistsByNameAsync(
        Guid projectId,
        string name,
        Guid? excludeStatusId = null);

    Task<bool> IsUsedByTasksAsync(Guid statusId);

    Task<bool> IsUsedByWorkflowTransitionsAsync(Guid statusId);

    Task<bool> IsUsedByBoardColumnsAsync(Guid statusId);

    Task RemoveAsync(taskStatus status);
}
