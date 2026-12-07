
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface ITaskLabelRepository
{
    Task AddAsync(TaskLabel taskLabel);

    Task<IReadOnlyList<TaskLabel>> GetByTaskIdAsync(Guid taskId);

    Task<bool> ExistsAsync(Guid taskId, Guid labelId);

    Task<TaskLabel?> GetByTaskAndLabelAsync(
        Guid taskId,
        Guid labelId);

    Task RemoveAsync(TaskLabel taskLabel);
}
