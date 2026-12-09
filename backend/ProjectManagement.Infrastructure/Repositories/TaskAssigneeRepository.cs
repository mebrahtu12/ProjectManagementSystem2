using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;
using ProjectManagement.Infrastructure.Data;

namespace ProjectManagement.Infrastructure.Repositories;

public class TaskAssigneeRepository(AppDbContext context)
    : ITaskAssigneeRepository
{
    public async Task AddAsync(TaskAssignee assignee)
    {
        await context.TaskAssignees.AddAsync(assignee);
    }

    public async Task<IReadOnlyList<TaskAssignee>> GetByTaskIdAsync(
        Guid taskId)
    {
        return await context.TaskAssignees
            .AsNoTracking()
            .Where(a => a.TaskId == taskId)
            .OrderBy(a => a.AssignedAt)
            .ToListAsync();
    }

    public async Task<TaskAssignee?> GetByIdAndTaskAsync(
        Guid taskId,
        Guid assigneeId)
    {
        return await context.TaskAssignees.FirstOrDefaultAsync(
            a => a.Id == assigneeId &&
                 a.TaskId == taskId);
    }

    public async Task<bool> ExistsAsync(
        Guid taskId,
        Guid projectMemberId)
    {
        return await context.TaskAssignees.AnyAsync(
            a => a.TaskId == taskId &&
                 a.ProjectMemberId == projectMemberId);
    }

    public Task RemoveAsync(TaskAssignee assignee)
    {
        context.TaskAssignees.Remove(assignee);

        return Task.CompletedTask;
    }
}
