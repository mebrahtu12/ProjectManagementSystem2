
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface ITeamMemberRepository
{
    Task AddAsync(TeamMember member);

    Task<IReadOnlyList<TeamMember>> GetByTeamIdAsync(
        Guid organizationId,
        Guid teamId);

    Task<TeamMember?> GetByIdAndTeamAsync(
        Guid organizationId,
        Guid teamId,
        Guid memberId);

    Task<TeamMember?> GetByTeamAndUserAsync(
        Guid teamId,
        Guid userId);

    Task<TeamMember?> GetActiveLeadByTeamIdAsync(Guid teamId);

    Task RemoveAsync(TeamMember member);
}
