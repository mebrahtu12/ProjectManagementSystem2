using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Infrastructure.Data;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Infrastructure.Repositories;

public class BoardRepository(AppDbContext context)
    : IBoardRepository
{
    public async Task AddAsync(Board board)
    {
        await context.Boards.AddAsync(board);
    }

    public async Task<IReadOnlyList<Board>> GetByProjectIdAsync(
        Guid projectId)
    {
        return await context.Boards
            .AsNoTracking()
            .Where(b => b.ProjectId == projectId)
            .OrderBy(b => b.Name)
            .ToListAsync();
    }

    public async Task<Board?> GetByIdAndProjectAsync(
        Guid projectId,
        Guid boardId)
    {
        return await context.Boards.FirstOrDefaultAsync(
            b => b.Id == boardId && b.ProjectId == projectId);
    }

    public async Task<bool> ExistsByNameAsync(
        Guid projectId,
        string name,
        Guid? excludeBoardId = null)
    {
        var normalizedName = name.Trim().ToLower();

        return await context.Boards.AnyAsync(b =>
            b.ProjectId == projectId &&
            b.Name.ToLower() == normalizedName &&
            (!excludeBoardId.HasValue ||
             b.Id != excludeBoardId.Value));
    }

    public Task<bool> HasColumnsAsync(Guid boardId)
    {
        return context.BoardColumns.AnyAsync(
            c => c.BoardId == boardId);
    }

    public Task<bool> HasTasksAsync(Guid boardId)
    {
        return context.BoardTasks.AnyAsync(
            t => t.BoardId == boardId);
    }

    public Task RemoveAsync(Board board)
    {
        context.Boards.Remove(board);
        return Task.CompletedTask;
    }
}
