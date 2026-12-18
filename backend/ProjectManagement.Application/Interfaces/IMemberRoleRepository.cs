
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface IMemberRoleRepository
{
    Task AddAsync(MemberRole memberRole);

    Task<IReadOnlyList<MemberRole>> GetByOrganizationMemberIdAsync(
        Guid organizationMemberId);
 
     Task<IReadOnlyList<MemberRole>> GetByOrganizationMemberIdsAsync(
        IReadOnlyCollection<Guid> organizationMemberIds);
        
    Task RemoveByOrganizationMemberIdAsync(
        Guid organizationMemberId);
}
