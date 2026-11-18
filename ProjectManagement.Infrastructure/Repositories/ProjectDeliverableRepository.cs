
using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;
using ProjectManagement.Infrastructure.Data;

namespace ProjectManagement.Infrastructure.Repositories;

public class ProjectDeliverableRepository(AppDbContext context)
    : IProjectDeliverableRepository
{
    public async Task AddAsync(ProjectDeliverable deliverable)
    {
        await context.ProjectDeliverables.AddAsync(deliverable);
    }

    public async Task<IReadOnlyList<ProjectDeliverable>>
        GetByMilestoneIdAsync(Guid milestoneId)
    {
        return await context.ProjectDeliverables
            .AsNoTracking()
            .Where(d => d.MilestoneId == milestoneId)
            .OrderBy(d => d.DueDate)
            .ToListAsync();
    }

    public async Task<ProjectDeliverable?> GetByIdAndMilestoneAsync(
        Guid milestoneId,
        Guid deliverableId)
    {
        return await context.ProjectDeliverables.FirstOrDefaultAsync(
            d => d.Id == deliverableId &&
                 d.MilestoneId == milestoneId);
    }

    public Task RemoveAsync(ProjectDeliverable deliverable)
    {
        context.ProjectDeliverables.Remove(deliverable);
        return Task.CompletedTask;
    }
}

