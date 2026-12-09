using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface IProjectRetrospectiveRepository
{
    Task AddAsync(ProjectRetrospective retrospective);

    Task<IReadOnlyList<ProjectRetrospective>> GetByProjectIdAsync(
        Guid projectId);

    Task<ProjectRetrospective?> GetByIdAndProjectAsync(
        Guid projectId,
        Guid retrospectiveId);

    Task RemoveAsync(ProjectRetrospective retrospective);
}
