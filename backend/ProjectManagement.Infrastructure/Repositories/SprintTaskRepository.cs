
using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Infrastructure.Data;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Infrastructure.Repositories;

public class SprintTaskRepository(AppDbContext context)
    : ISprintTaskRepository
{
    public async Task AddAsync(SprintTask sprintTask)
    {
        await context.SprintTasks.AddAsync(sprintTask);
    }

    public async Task<IReadOnlyList<SprintTask>> GetBySprintIdAsync(
        Guid sprintId)
    {
        return await context.SprintTasks
            .AsNoTracking()
            .Where(st => st.SprintId == sprintId)
            .OrderBy(st => st.AddedAt)
            .ToListAsync();
    }

    public async Task<SprintTask?> GetBySprintAndTaskAsync(
        Guid sprintId,
        Guid taskId)
    {
        return await context.SprintTasks.FirstOrDefaultAsync(st =>
            st.SprintId == sprintId &&
            st.TaskId == taskId);
    }

    public async Task<bool> IsTaskAssignedToAnotherActiveSprintAsync(
        Guid taskId,
        Guid excludeSprintId)
    {
        return await context.SprintTasks.AnyAsync(st =>
            st.TaskId == taskId &&
            st.SprintId != excludeSprintId &&
            context.Sprints.Any(s =>
                s.Id == st.SprintId &&
                s.Status == "Active"));
    }

    public Task RemoveAsync(SprintTask sprintTask)
    {
        context.SprintTasks.Remove(sprintTask);
        return Task.CompletedTask;
    }
}
