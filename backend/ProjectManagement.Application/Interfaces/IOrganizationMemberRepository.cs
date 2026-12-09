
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

    // Find active or inactive membership.
    Task<OrganizationMember?> GetAnyByOrganizationAndUserAsync(
        Guid organizationId,
        Guid userId);

    // Add a new membership.
    Task AddAsync(OrganizationMember member);

    Task<OrganizationMember?> GetByIdAndOrganizationAsync(
    Guid organizationId,
    Guid memberId);
}
