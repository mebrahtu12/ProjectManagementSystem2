using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Infrastructure.Data;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Infrastructure.Repositories;

public class BoardColumnRepository(AppDbContext context)
    : IBoardColumnRepository
{
    public async Task AddAsync(BoardColumn column)
    {
        await context.BoardColumns.AddAsync(column);
    }

    public async Task<IReadOnlyList<BoardColumn>> GetByBoardIdAsync(
        Guid boardId)
    {
        return await context.BoardColumns
            .AsNoTracking()
            .Where(c => c.BoardId == boardId)
            .OrderBy(c => c.SortOrder)
            .ToListAsync();
    }

    public async Task<BoardColumn?> GetByIdAndBoardAsync(
        Guid boardId,
        Guid columnId)
    {
        return await context.BoardColumns.FirstOrDefaultAsync(
            c => c.Id == columnId && c.BoardId == boardId);
    }

    public async Task<bool> ExistsBySortOrderAsync(
        Guid boardId,
        int sortOrder,
        Guid? excludeColumnId = null)
    {
        return await context.BoardColumns.AnyAsync(c =>
            c.BoardId == boardId &&
            c.SortOrder == sortOrder &&
            (!excludeColumnId.HasValue ||
             c.Id != excludeColumnId.Value));
    }

    public Task<bool> HasTasksAsync(Guid columnId)
    {
        return context.BoardTasks.AnyAsync(
            t => t.ColumnId == columnId);
    }

    public Task<int> CountTasksAsync(Guid columnId)
    {
        return context.BoardTasks.CountAsync(
            t => t.ColumnId == columnId);
    }

    public Task RemoveAsync(BoardColumn column)
    {
        context.BoardColumns.Remove(column);
        return Task.CompletedTask;
    }
}
