using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;
using ProjectManagement.Infrastructure.Data;

namespace ProjectManagement.Infrastructure.Repositories;

public class ProjectGoalRepository(AppDbContext context)
    : IProjectGoalRepository
{
    public async Task AddAsync(ProjectGoal goal)
    {
        await context.ProjectGoals.AddAsync(goal);
    }

    public async Task<IReadOnlyList<ProjectGoal>> GetByProjectIdAsync(
        Guid projectId)
    {
        return await context.ProjectGoals
            .AsNoTracking()
            .Where(g => g.ProjectId == projectId)
            .OrderBy(g => g.DueDate)
            .ThenBy(g => g.Title)
            .ToListAsync();
    }

    public async Task<ProjectGoal?> GetByIdAndProjectAsync(
        Guid projectId,
        Guid goalId)
    {
        return await context.ProjectGoals
            .FirstOrDefaultAsync(g =>
                g.ProjectId == projectId &&
                g.Id == goalId);
    }

    public async Task<bool> HasChildrenAsync(Guid goalId)
    {
        return await context.ProjectGoals
            .AnyAsync(g =>
                g.ParentId == goalId &&
                g.Id != goalId);
    }

    public Task RemoveAsync(ProjectGoal goal)
    {
        context.ProjectGoals.Remove(goal);
        return Task.CompletedTask;
    }
}
