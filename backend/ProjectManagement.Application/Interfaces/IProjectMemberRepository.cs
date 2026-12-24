
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface IProjectMemberRepository
{
    Task AddAsync(ProjectMember member);

    Task<IReadOnlyList<ProjectMember>> GetByProjectIdAsync(
        Guid projectId);

    Task<ProjectMember?> GetByIdAndProjectAsync(
        Guid projectId,
        Guid memberId);

    Task<IReadOnlyList<ProjectMember>> GetByUserIdAsync(
        Guid userId);

    Task<ProjectMember?> GetByProjectAndUserAsync(
        Guid projectId,
        Guid userId);

    Task RemoveAsync(ProjectMember member);
}
