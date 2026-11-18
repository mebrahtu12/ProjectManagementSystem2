
using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Infrastructure.Data;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Infrastructure.Repositories;

public class SprintRepository(AppDbContext context)
    : ISprintRepository
{
    public async Task AddAsync(Sprint sprint)
    {
        await context.Sprints.AddAsync(sprint);
    }

    public async Task<IReadOnlyList<Sprint>> GetByProjectIdAsync(
        Guid projectId)
    {
        return await context.Sprints
            .AsNoTracking()
            .Where(s => s.ProjectId == projectId)
            .OrderBy(s => s.StartDate)
            .ToListAsync();
    }

    public async Task<Sprint?> GetByIdAndProjectAsync(
        Guid projectId,
        Guid sprintId)
    {
        return await context.Sprints.FirstOrDefaultAsync(s =>
            s.ProjectId == projectId &&
            s.Id == sprintId);
    }

    public async Task<bool> ExistsByNameAsync(
        Guid projectId,
        string name,
        Guid? excludeSprintId = null)
    {
        var normalizedName = name.Trim().ToLower();

        return await context.Sprints.AnyAsync(s =>
            s.ProjectId == projectId &&
            s.Name.ToLower() == normalizedName &&
            (!excludeSprintId.HasValue ||
             s.Id != excludeSprintId.Value));
    }

    public async Task<bool> HasTasksAsync(Guid sprintId)
    {
        return await context.SprintTasks.AnyAsync(st =>
            st.SprintId == sprintId);
    }

    public Task RemoveAsync(Sprint sprint)
    {
        context.Sprints.Remove(sprint);
        return Task.CompletedTask;
    }
}

