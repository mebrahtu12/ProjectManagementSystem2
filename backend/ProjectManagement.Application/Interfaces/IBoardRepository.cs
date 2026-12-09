using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface IBoardRepository
{
    Task AddAsync(Board board);

    Task<IReadOnlyList<Board>> GetByProjectIdAsync(Guid projectId);

    Task<Board?> GetByIdAndProjectAsync(
        Guid projectId,
        Guid boardId);

    Task<bool> ExistsByNameAsync(
        Guid projectId,
        string name,
        Guid? excludeBoardId = null);

    Task<bool> HasColumnsAsync(Guid boardId);

    Task<bool> HasTasksAsync(Guid boardId);

    Task RemoveAsync(Board board);
}
