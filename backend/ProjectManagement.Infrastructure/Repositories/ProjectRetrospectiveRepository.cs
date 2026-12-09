using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Infrastructure.Data;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Infrastructure.Repositories;

public class ProjectRetrospectiveRepository(AppDbContext context)
    : IProjectRetrospectiveRepository
{
    public async Task AddAsync(ProjectRetrospective retrospective)
    {
        await context.ProjectRetrospectives.AddAsync(retrospective);
    }

    public async Task<IReadOnlyList<ProjectRetrospective>> GetByProjectIdAsync(
        Guid projectId)
    {
        return await context.ProjectRetrospectives
            .AsNoTracking()
            .Where(r => r.ProjectId == projectId)
            .OrderByDescending(r => r.HeldAt)
            .ToListAsync();
    }

    public async Task<ProjectRetrospective?> GetByIdAndProjectAsync(
        Guid projectId,
        Guid retrospectiveId)
    {
        return await context.ProjectRetrospectives.FirstOrDefaultAsync(
            r => r.Id == retrospectiveId &&
                 r.ProjectId == projectId);
    }

    public Task RemoveAsync(ProjectRetrospective retrospective)
    {
        context.ProjectRetrospectives.Remove(retrospective);
        return Task.CompletedTask;
    }
}
