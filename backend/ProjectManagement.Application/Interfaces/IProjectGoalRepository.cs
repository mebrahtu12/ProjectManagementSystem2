using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface IProjectGoalRepository
{
    Task AddAsync(ProjectGoal goal);

    Task<IReadOnlyList<ProjectGoal>> GetByProjectIdAsync(
        Guid projectId);

    Task<ProjectGoal?> GetByIdAndProjectAsync(
        Guid projectId,
        Guid goalId);

    Task<bool> HasChildrenAsync(Guid goalId);

    Task RemoveAsync(ProjectGoal goal);
}
