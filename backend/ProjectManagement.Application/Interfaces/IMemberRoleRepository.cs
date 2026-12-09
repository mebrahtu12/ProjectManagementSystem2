
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface IMemberRoleRepository
{
    Task AddAsync(MemberRole memberRole);

    Task<IReadOnlyList<MemberRole>> GetByOrganizationMemberIdAsync(
        Guid organizationMemberId);

    Task RemoveByOrganizationMemberIdAsync(
        Guid organizationMemberId);
}
