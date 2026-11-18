
using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;
using ProjectManagement.Infrastructure.Data;

namespace ProjectManagement.Infrastructure.Repositories;

public class WorkflowTransitionRepository(AppDbContext context)
    : IWorkflowTransitionRepository
{
    public async Task AddAsync(WorkflowTransition transition)
    {
        await context.WorkflowTransitions.AddAsync(transition);
    }

    public async Task<IReadOnlyList<WorkflowTransition>> GetByProjectIdAsync(
        Guid projectId)
    {
        return await context.WorkflowTransitions
            .AsNoTracking()
            .Where(t => t.ProjectId == projectId)
            .OrderBy(t => t.FromStatusId)
            .ToListAsync();
    }

    public async Task<WorkflowTransition?> GetByIdAndProjectAsync(
        Guid projectId,
        Guid transitionId)
    {
        return await context.WorkflowTransitions
            .FirstOrDefaultAsync(t =>
                t.ProjectId == projectId &&
                t.Id == transitionId);
    }

    public async Task<bool> ExistsAsync(
        Guid projectId,
        Guid fromStatusId,
        Guid toStatusId,
        Guid? excludeTransitionId = null)
    {
        return await context.WorkflowTransitions.AnyAsync(t =>
            t.ProjectId == projectId &&
            t.FromStatusId == fromStatusId &&
            t.ToStatusId == toStatusId &&
            (!excludeTransitionId.HasValue ||
             t.Id != excludeTransitionId.Value));
    }

    public Task RemoveAsync(WorkflowTransition transition)
    {
        context.WorkflowTransitions.Remove(transition);
        return Task.CompletedTask;
    }
}

