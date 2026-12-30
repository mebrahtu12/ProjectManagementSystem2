using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface ITeamRepository
{
    Task AddAsync(Team team);

    Task RemoveAsync(Team team);

    Task<IReadOnlyList<Team>> GetByOrganizationIdAsync(
        Guid organizationId);

    Task<Team?> GetByIdAndOrganizationAsync(
        Guid organizationId,
        Guid teamId);

    Task<bool> ExistsByNameAsync(
      Guid organizationId,
      string name,
      Guid? excludeTeamId = null);
}
