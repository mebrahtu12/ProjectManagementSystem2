using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface IGoalTaskLinkRepository
{
    Task AddAsync(GoalTaskLink link);

    Task<IReadOnlyList<GoalTaskLink>> GetByGoalIdAsync(
        Guid goalId);

    Task<GoalTaskLink?> GetByIdAndGoalAsync(
        Guid goalId,
        Guid linkId);

    Task<GoalTaskLink?> GetByGoalAndTaskAsync(
        Guid goalId,
        Guid taskId);

    Task RemoveAsync(GoalTaskLink link);
}
