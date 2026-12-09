
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface IProjectRepository
{
    Task AddAsync(Project project);

    Task<IReadOnlyList<Project>> GetByOrganizationIdAsync(
        Guid organizationId);

    Task<Project?> GetByIdAndOrganizationAsync(
        Guid organizationId,
        Guid projectId);

    Task<bool> ExistsByKeyAsync(
        Guid organizationId,
        string key,
        Guid? excludeProjectId = null);
}
