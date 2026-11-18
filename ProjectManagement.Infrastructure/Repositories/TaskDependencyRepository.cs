
using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Infrastructure.Data;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Infrastructure.Repositories;

public class TaskDependencyRepository(AppDbContext context)
    : ITaskDependencyRepository
{
    public async Task AddAsync(TaskDependency dependency)
    {
        await context.TaskDependencies.AddAsync(dependency);
    }

    public async Task<IReadOnlyList<TaskDependency>> GetByProjectIdAsync(
        Guid projectId)
    {
        return await context.TaskDependencies
            .AsNoTracking()
            .Where(d =>
                context.Tasks.Any(t =>
                    t.Id == d.PredecessorTaskId &&
                    t.ProjectId == projectId) &&
                context.Tasks.Any(t =>
                    t.Id == d.SuccessorTaskId &&
                    t.ProjectId == projectId))
            .OrderBy(d => d.PredecessorTaskId)
            .ToListAsync();
    }

    public async Task<TaskDependency?> GetByIdAndProjectAsync(
        Guid projectId,
        Guid dependencyId)
    {
        return await context.TaskDependencies
            .FirstOrDefaultAsync(d =>
                d.Id == dependencyId &&
                context.Tasks.Any(t =>
                    t.Id == d.PredecessorTaskId &&
                    t.ProjectId == projectId) &&
                context.Tasks.Any(t =>
                    t.Id == d.SuccessorTaskId &&
                    t.ProjectId == projectId));
    }

    public async Task<bool> ExistsAsync(
        Guid predecessorTaskId,
        Guid successorTaskId,
        Guid? excludeDependencyId = null)
    {
        return await context.TaskDependencies.AnyAsync(d =>
            d.PredecessorTaskId == predecessorTaskId &&
            d.SuccessorTaskId == successorTaskId &&
            (!excludeDependencyId.HasValue ||
             d.Id != excludeDependencyId.Value));
    }

    public Task RemoveAsync(TaskDependency dependency)
    {
        context.TaskDependencies.Remove(dependency);
        return Task.CompletedTask;
    }
}

