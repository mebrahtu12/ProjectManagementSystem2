
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface ISprintRepository
{
    Task AddAsync(Sprint sprint);

    Task<IReadOnlyList<Sprint>> GetByProjectIdAsync(
        Guid projectId);

    Task<Sprint?> GetByIdAndProjectAsync(
        Guid projectId,
        Guid sprintId);

    Task<bool> ExistsByNameAsync(
        Guid projectId,
        string name,
        Guid? excludeSprintId = null);

    Task<bool> HasTasksAsync(Guid sprintId);

    Task RemoveAsync(Sprint sprint);
}
