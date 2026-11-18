using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;
using ProjectManagement.Infrastructure.Data;

namespace ProjectManagement.Infrastructure.Repositories;

public class ProjectBaselineRepository(AppDbContext context)
    : IProjectBaselineRepository
{
    public async Task AddAsync(ProjectBaseline baseline)
    {
        await context.ProjectBaselines.AddAsync(baseline);
    }

    public async Task<IReadOnlyList<ProjectBaseline>> GetByProjectIdAsync(
        Guid projectId)
    {
        return await context.ProjectBaselines
            .AsNoTracking()
            .Where(b => b.ProjectId == projectId)
            .OrderByDescending(b => b.CapturedAt)
            .ToListAsync();
    }

    public async Task<ProjectBaseline?> GetByIdAndProjectAsync(
        Guid projectId,
        Guid baselineId)
    {
        return await context.ProjectBaselines
            .FirstOrDefaultAsync(b =>
                b.ProjectId == projectId &&
                b.Id == baselineId);
    }

    public Task RemoveAsync(ProjectBaseline baseline)
    {
        context.ProjectBaselines.Remove(baseline);
        return Task.CompletedTask;
    }
}

