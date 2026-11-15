using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface IOrganizationMemberRepository
{
    Task<bool> IsMemberAsync(
        Guid organizationId,
        Guid userId);

    Task<IReadOnlyList<OrganizationMember>>
        GetByOrganizationIdAsync(Guid organizationId);
    Task<OrganizationMember?> GetByOrganizationAndUserAsync(
    Guid organizationId,
    Guid userId);
}
