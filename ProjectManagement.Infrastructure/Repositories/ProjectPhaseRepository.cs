
using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;
using ProjectManagement.Infrastructure.Data;

namespace ProjectManagement.Infrastructure.Repositories;

public class ProjectPhaseRepository : IProjectPhaseRepository
{
    private readonly AppDbContext _context;

    public ProjectPhaseRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(ProjectPhase phase)
    {
        await _context.ProjectPhases.AddAsync(phase);
    }

    public async Task<IReadOnlyList<ProjectPhase>> GetByProjectIdAsync(
        Guid projectId)
    {
        return await _context.ProjectPhases
            .Where(phase => phase.ProjectId == projectId)
            .OrderBy(phase => phase.SortOrder)
            .ToListAsync();
    }

    public async Task<ProjectPhase?> GetByIdAndProjectAsync(
        Guid projectId,
        Guid phaseId)
    {
        return await _context.ProjectPhases
            .FirstOrDefaultAsync(phase =>
                phase.Id == phaseId &&
                phase.ProjectId == projectId);
    }

    public async Task<bool> ExistsBySortOrderAsync(
        Guid projectId,
        int sortOrder,
        Guid? excludePhaseId = null)
    {
        var query = _context.ProjectPhases
            .Where(phase =>
                phase.ProjectId == projectId &&
                phase.SortOrder == sortOrder);

        if (excludePhaseId.HasValue)
        {
            query = query.Where(phase =>
                phase.Id != excludePhaseId.Value);
        }

        return await query.AnyAsync();
    }

    public async Task<bool> HasMilestonesAsync(Guid phaseId)
    {
        return await _context.ProjectMilestones
            .AnyAsync(milestone => milestone.PhaseId == phaseId);
    }

    public Task RemoveAsync(ProjectPhase phase)
    {
        _context.ProjectPhases.Remove(phase);
        return Task.CompletedTask;
    }
}

