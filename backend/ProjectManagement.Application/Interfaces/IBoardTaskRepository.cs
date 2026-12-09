using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface IBoardTaskRepository
{
    Task AddAsync(BoardTask boardTask);

    Task<IReadOnlyList<BoardTask>> GetByBoardIdAsync(
        Guid boardId);

    Task<BoardTask?> GetByBoardAndTaskAsync(
        Guid boardId,
        Guid taskId);

    Task<bool> ExistsAsync(
        Guid boardId,
        Guid taskId);

    Task<int> CountByColumnAsync(Guid columnId);

    Task RemoveAsync(BoardTask boardTask);
}
