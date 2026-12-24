using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;
using ProjectManagement.Infrastructure.Data;

namespace ProjectManagement.Infrastructure.Repositories;

public class TaskStatusRepository(AppDbContext context)
    : ITaskStatusRepository
{
    public async Task AddAsync(taskStatus status)
    {
        await context.TaskStatuses.AddAsync(status);
    }

    public async Task<IReadOnlyList<taskStatus>> GetByProjectIdAsync(
        Guid projectId)
    {
        return await context.TaskStatuses
            .AsNoTracking()
            .Where(s => s.ProjectId == projectId)
            .OrderBy(s => s.SortOrder)
            .ThenBy(s => s.Name)
            .ThenBy(s => s.Id)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<taskStatus>> GetTrackedByProjectIdAsync(
        Guid projectId)
    {
        return await context.TaskStatuses
            .Where(s => s.ProjectId == projectId)
            .OrderBy(s => s.SortOrder)
            .ThenBy(s => s.Name)
            .ThenBy(s => s.Id)
            .ToListAsync();
    }

    public async Task<taskStatus?> GetByIdAndProjectAsync(
        Guid projectId,
        Guid statusId)
    {
        return await context.TaskStatuses
            .FirstOrDefaultAsync(s =>
                s.Id == statusId &&
                s.ProjectId == projectId);
    }

    public async Task<bool> ExistsByNameAsync(
        Guid projectId,
        string name,
        Guid? excludeStatusId = null)
    {
        return await context.TaskStatuses.AnyAsync(s =>
            s.ProjectId == projectId &&
            s.Name.ToLower() == name.Trim().ToLower() &&
            (!excludeStatusId.HasValue ||
             s.Id != excludeStatusId.Value));
    }

    public async Task<bool> IsUsedByTasksAsync(Guid statusId)
    {
        return await context.Tasks.AnyAsync(t =>
            t.StatusId == statusId);
    }

    public async Task<bool> IsUsedByWorkflowTransitionsAsync(Guid statusId)
    {
        return await context.WorkflowTransitions.AnyAsync(t =>
            t.FromStatusId == statusId ||
            t.ToStatusId == statusId);
    }

    public async Task<bool> IsUsedByBoardColumnsAsync(Guid statusId)
    {
        return await context.BoardColumns.AnyAsync(c =>
            c.StatusId == statusId);
    }

    public Task RemoveAsync(taskStatus status)
    {
        context.TaskStatuses.Remove(status);
        return Task.CompletedTask;
    }
}
