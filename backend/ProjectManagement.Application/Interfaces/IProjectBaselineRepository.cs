using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface IProjectBaselineRepository
{
    Task AddAsync(ProjectBaseline baseline);

    Task<IReadOnlyList<ProjectBaseline>> GetByProjectIdAsync(
        Guid projectId);

    Task<ProjectBaseline?> GetByIdAndProjectAsync(
        Guid projectId,
        Guid baselineId);

    Task RemoveAsync(ProjectBaseline baseline);
}
