
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface ISprintTaskRepository
{
    Task AddAsync(SprintTask sprintTask);

    Task<IReadOnlyList<SprintTask>> GetBySprintIdAsync(
        Guid sprintId);

    Task<SprintTask?> GetBySprintAndTaskAsync(
        Guid sprintId,
        Guid taskId);

    Task<bool> IsTaskAssignedToAnotherActiveSprintAsync(
        Guid taskId,
        Guid excludeSprintId);

    Task RemoveAsync(SprintTask sprintTask);
}

