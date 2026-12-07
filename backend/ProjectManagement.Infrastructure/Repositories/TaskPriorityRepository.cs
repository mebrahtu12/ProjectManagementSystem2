using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;
using ProjectManagement.Infrastructure.Data;

namespace ProjectManagement.Infrastructure.Repositories;

public class TaskPriorityRepository(AppDbContext context)
    : ITaskPriorityRepository
{
    public async Task AddAsync(TaskPriority priority)
    {
        await context.TaskPriorities.AddAsync(priority);
    }

    public async Task<IReadOnlyList<TaskPriority>> GetByProjectIdAsync(
        Guid projectId)
    {
        return await context.TaskPriorities
            .AsNoTracking()
            .Where(p => p.ProjectId == projectId)
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    public async Task<TaskPriority?> GetByIdAndProjectAsync(
        Guid projectId,
        Guid priorityId)
    {
        return await context.TaskPriorities
            .FirstOrDefaultAsync(p =>
                p.Id == priorityId &&
                p.ProjectId == projectId);
    }

    public async Task<bool> ExistsByNameAsync(
        Guid projectId,
        string name,
        Guid? excludePriorityId = null)
    {
        return await context.TaskPriorities.AnyAsync(p =>
            p.ProjectId == projectId &&
            p.Name.ToLower() == name.Trim().ToLower() &&
            (!excludePriorityId.HasValue ||
             p.Id != excludePriorityId.Value));
    }

    public async Task<bool> IsUsedByTasksAsync(Guid priorityId)
    {
        return await context.Tasks.AnyAsync(t =>
            t.PriorityId == priorityId);
    }

    public Task RemoveAsync(TaskPriority priority)
    {
        context.TaskPriorities.Remove(priority);
        return Task.CompletedTask;
    }
}
