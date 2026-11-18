
using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Infrastructure.Data;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Infrastructure.Repositories;

public class TaskLabelRepository(AppDbContext context)
    : ITaskLabelRepository
{
    public async Task AddAsync(TaskLabel taskLabel)
    {
        await context.TaskLabels.AddAsync(taskLabel);
    }

    public async Task<IReadOnlyList<TaskLabel>> GetByTaskIdAsync(
        Guid taskId)
    {
        return await context.TaskLabels
            .AsNoTracking()
            .Where(tl => tl.TaskId == taskId)
            .ToListAsync();
    }

    public async Task<bool> ExistsAsync(Guid taskId, Guid labelId)
    {
        return await context.TaskLabels.AnyAsync(tl =>
            tl.TaskId == taskId &&
            tl.LabelId == labelId);
    }

    public async Task<TaskLabel?> GetByTaskAndLabelAsync(
        Guid taskId,
        Guid labelId)
    {
        return await context.TaskLabels.FirstOrDefaultAsync(tl =>
            tl.TaskId == taskId &&
            tl.LabelId == labelId);
    }

    public Task RemoveAsync(TaskLabel taskLabel)
    {
        context.TaskLabels.Remove(taskLabel);
        return Task.CompletedTask;
    }
}

