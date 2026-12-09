
using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Infrastructure.Data;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Infrastructure.Repositories;

public class TaskRepository(AppDbContext context) : ITaskRepository
{
    public async Task AddAsync(Tasks task)
    {
        await context.Tasks.AddAsync(task);
    }

    public async Task<IReadOnlyList<Tasks>> GetByProjectIdAsync(
        Guid projectId)
    {
        return await context.Tasks
            .AsNoTracking()
            .Where(t => t.ProjectId == projectId)
            .OrderBy(t => t.StartDate)
            .ThenBy(t => t.SortKey)
            .ToListAsync();
    }

    public async Task<Tasks?> GetByIdAndProjectAsync(
        Guid projectId,
        Guid taskId)
    {
        return await context.Tasks.FirstOrDefaultAsync(t =>
            t.Id == taskId &&
            t.ProjectId == projectId);
    }

    public async Task<bool> HasChildrenAsync(Guid taskId)
    {
        return await context.Tasks.AnyAsync(t =>
            t.ParentTaskId == taskId &&
            t.Id != taskId);
    }

    public Task RemoveAsync(Tasks task)
    {
        context.Tasks.Remove(task);
        return Task.CompletedTask;
    }
}
