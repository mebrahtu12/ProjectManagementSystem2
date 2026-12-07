using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface IBoardColumnRepository
{
    Task AddAsync(BoardColumn column);

    Task<IReadOnlyList<BoardColumn>> GetByBoardIdAsync(
        Guid boardId);

    Task<BoardColumn?> GetByIdAndBoardAsync(
        Guid boardId,
        Guid columnId);

    Task<bool> ExistsBySortOrderAsync(
        Guid boardId,
        int sortOrder,
        Guid? excludeColumnId = null);

    Task<bool> HasTasksAsync(Guid columnId);

    Task<int> CountTasksAsync(Guid columnId);

    Task RemoveAsync(BoardColumn column);
}
