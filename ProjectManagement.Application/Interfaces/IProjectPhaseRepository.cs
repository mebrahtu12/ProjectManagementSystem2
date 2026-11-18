using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface IProjectPhaseRepository
{
    Task AddAsync(ProjectPhase phase);

    Task<IReadOnlyList<ProjectPhase>> GetByProjectIdAsync(
        Guid projectId);

    Task<ProjectPhase?> GetByIdAndProjectAsync(
        Guid projectId,
        Guid phaseId);

    Task<bool> ExistsBySortOrderAsync(
        Guid projectId,
        int sortOrder,
        Guid? excludePhaseId = null);

    Task<bool> HasMilestonesAsync(Guid phaseId);

    Task RemoveAsync(ProjectPhase phase);
}
