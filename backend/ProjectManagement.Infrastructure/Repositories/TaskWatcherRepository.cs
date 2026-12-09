using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;
using ProjectManagement.Infrastructure.Data;

namespace ProjectManagement.Infrastructure.Repositories;

public class TaskWatcherRepository(AppDbContext context)
    : ITaskWatcherRepository
{
    public async Task AddAsync(TaskWatcher watcher)
    {
        await context.TaskWatchers.AddAsync(watcher);
    }

    public async Task<IReadOnlyList<TaskWatcher>> GetByTaskIdAsync(
        Guid taskId)
    {
        return await context.TaskWatchers
            .AsNoTracking()
            .Where(w => w.TaskId == taskId)
            .ToListAsync();
    }

    public async Task<TaskWatcher?> GetByTaskAndUserAsync(
        Guid taskId,
        Guid userId)
    {
        return await context.TaskWatchers.FirstOrDefaultAsync(
            w => w.TaskId == taskId && w.UserId == userId);
    }

    public async Task<bool> ExistsAsync(
        Guid taskId,
        Guid userId)
    {
        return await context.TaskWatchers.AnyAsync(
            w => w.TaskId == taskId && w.UserId == userId);
    }

    public Task RemoveAsync(TaskWatcher watcher)
    {
        context.TaskWatchers.Remove(watcher);
        return Task.CompletedTask;
    }
}
