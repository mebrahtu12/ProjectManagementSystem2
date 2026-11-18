
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface ITaskRepository
{
    Task AddAsync(Tasks task);

    Task<IReadOnlyList<Tasks>> GetByProjectIdAsync(Guid projectId);

    Task<Tasks?> GetByIdAndProjectAsync(
        Guid projectId,
        Guid taskId);

    Task<bool> HasChildrenAsync(Guid taskId);

    Task RemoveAsync(Tasks task);
}

