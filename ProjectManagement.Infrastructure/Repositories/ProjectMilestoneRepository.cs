
using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;
using ProjectManagement.Infrastructure.Data;

namespace ProjectManagement.Infrastructure.Repositories;

public class ProjectMilestoneRepository(AppDbContext context)
    : IProjectMilestoneRepository
{
    public async Task AddAsync(ProjectMilestone milestone)
    {
        await context.ProjectMilestones.AddAsync(milestone);
    }

    public async Task<IReadOnlyList<ProjectMilestone>>
        GetByProjectIdAsync(Guid projectId)
    {
        return await context.ProjectMilestones
            .AsNoTracking()
            .Where(m => m.ProjectId == projectId)
            .OrderBy(m => m.DueDate)
            .ToListAsync();
    }

    public async Task<ProjectMilestone?> GetByIdAndProjectAsync(
        Guid projectId,
        Guid milestoneId)
    {
        return await context.ProjectMilestones.FirstOrDefaultAsync(
            m => m.Id == milestoneId &&
                 m.ProjectId == projectId);
    }

    public async Task<IReadOnlyList<ProjectMilestone>>
        GetByPhaseIdAsync(Guid phaseId)
    {
        return await context.ProjectMilestones
            .AsNoTracking()
            .Where(m => m.PhaseId == phaseId)
            .OrderBy(m => m.DueDate)
            .ToListAsync();
    }

    public async Task<bool> HasDeliverablesAsync(Guid milestoneId)
    {
        return await context.ProjectDeliverables
            .AnyAsync(d => d.MilestoneId == milestoneId);
    }

    public Task RemoveAsync(ProjectMilestone milestone)
    {
        context.ProjectMilestones.Remove(milestone);
        return Task.CompletedTask;
    }
}

