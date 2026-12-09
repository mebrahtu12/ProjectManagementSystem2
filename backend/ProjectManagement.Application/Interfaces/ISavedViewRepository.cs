using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface ISavedViewRepository
{
    Task AddAsync(SavedView savedView);

    Task<IReadOnlyList<SavedView>> GetAccessibleViewsAsync(
        Guid projectId,
        Guid userId);

    Task<SavedView?> GetByIdAsync(Guid savedViewId);

    Task<bool> ExistsByNameAsync(
        Guid projectId,
        Guid ownerId,
        string name,
        Guid? excludeId = null);

    Task RemoveAsync(SavedView savedView);
}
