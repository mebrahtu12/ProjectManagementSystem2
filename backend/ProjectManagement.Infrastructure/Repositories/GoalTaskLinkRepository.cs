using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Infrastructure.Data;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Infrastructure.Repositories;

public class GoalTaskLinkRepository(AppDbContext context)
    : IGoalTaskLinkRepository
{
    public async Task AddAsync(GoalTaskLink link)
    {
        await context.GoalTaskLinks.AddAsync(link);
    }

    public async Task<IReadOnlyList<GoalTaskLink>> GetByGoalIdAsync(
        Guid goalId)
    {
        return await context.GoalTaskLinks
            .AsNoTracking()
            .Where(x => x.GoalId == goalId)
            .ToListAsync();
    }

    public async Task<GoalTaskLink?> GetByIdAndGoalAsync(
        Guid goalId,
        Guid linkId)
    {
        return await context.GoalTaskLinks.FirstOrDefaultAsync(
            x => x.Id == linkId && x.GoalId == goalId);
    }

    public async Task<GoalTaskLink?> GetByGoalAndTaskAsync(
        Guid goalId,
        Guid taskId)
    {
        return await context.GoalTaskLinks.FirstOrDefaultAsync(
            x => x.GoalId == goalId && x.TaskId == taskId);
    }

    public Task RemoveAsync(GoalTaskLink link)
    {
        context.GoalTaskLinks.Remove(link);
        return Task.CompletedTask;
    }
}
