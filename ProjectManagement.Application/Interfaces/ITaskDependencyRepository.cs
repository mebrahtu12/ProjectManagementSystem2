
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface ITaskDependencyRepository
{
    Task AddAsync(TaskDependency dependency);

    Task<IReadOnlyList<TaskDependency>> GetByProjectIdAsync(
        Guid projectId);

    Task<TaskDependency?> GetByIdAndProjectAsync(
        Guid projectId,
        Guid dependencyId);

    Task<bool> ExistsAsync(
        Guid predecessorTaskId,
        Guid successorTaskId,
        Guid? excludeDependencyId = null);

    Task RemoveAsync(TaskDependency dependency);
}

