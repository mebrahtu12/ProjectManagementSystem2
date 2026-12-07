using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Infrastructure.Data;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Infrastructure.Repositories;

public class BoardTaskRepository(AppDbContext context)
    : IBoardTaskRepository
{
    public async Task AddAsync(BoardTask boardTask)
    {
        await context.BoardTasks.AddAsync(boardTask);
    }

    public async Task<IReadOnlyList<BoardTask>> GetByBoardIdAsync(
        Guid boardId)
    {
        return await context.BoardTasks
            .AsNoTracking()
            .Where(t => t.BoardId == boardId)
            .OrderBy(t => t.Rank)
            .ToListAsync();
    }

    public async Task<BoardTask?> GetByBoardAndTaskAsync(
        Guid boardId,
        Guid taskId)
    {
        return await context.BoardTasks.FirstOrDefaultAsync(
            t => t.BoardId == boardId && t.TaskId == taskId);
    }

    public Task<bool> ExistsAsync(Guid boardId, Guid taskId)
    {
        return context.BoardTasks.AnyAsync(
            t => t.BoardId == boardId && t.TaskId == taskId);
    }

    public Task<int> CountByColumnAsync(Guid columnId)
    {
        return context.BoardTasks.CountAsync(
            t => t.ColumnId == columnId);
    }

    public Task RemoveAsync(BoardTask boardTask)
    {
        context.BoardTasks.Remove(boardTask);
        return Task.CompletedTask;
    }
}
