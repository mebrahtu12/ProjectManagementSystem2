
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface IProjectMilestoneRepository
{
    Task AddAsync(ProjectMilestone milestone);

    Task<IReadOnlyList<ProjectMilestone>> GetByProjectIdAsync(
        Guid projectId);

    Task<ProjectMilestone?> GetByIdAndProjectAsync(
        Guid projectId,
        Guid milestoneId);

    Task<IReadOnlyList<ProjectMilestone>> GetByPhaseIdAsync(
        Guid phaseId);

    Task<bool> HasDeliverablesAsync(Guid milestoneId);

    Task RemoveAsync(ProjectMilestone milestone);
}

