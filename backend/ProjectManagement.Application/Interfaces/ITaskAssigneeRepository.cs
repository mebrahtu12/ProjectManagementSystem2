using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface ITaskAssigneeRepository
{
    Task AddAsync(TaskAssignee assignee);

    Task<IReadOnlyList<TaskAssignee>> GetByTaskIdAsync(
        Guid taskId);

    Task<TaskAssignee?> GetByIdAndTaskAsync(
        Guid taskId,
        Guid assigneeId);

    Task<bool> ExistsAsync(
        Guid taskId,
        Guid projectMemberId);

    Task RemoveAsync(TaskAssignee assignee);
}
