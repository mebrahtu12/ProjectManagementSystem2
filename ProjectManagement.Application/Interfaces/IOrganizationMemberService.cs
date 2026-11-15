using ProjectManagement.Application.DTOs.Organizations;

namespace ProjectManagement.Application.Interfaces;

public interface IOrganizationMemberService
{
    Task<IReadOnlyList<OrganizationMemberResponseDto>?> GetMembersAsync(
        Guid organizationId,
        Guid requestingUserId);
}