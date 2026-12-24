
using ProjectManagement.Application.DTOs.Organizations;
using ProjectManagement.Application.DTOs.OrganizationMembers;

namespace ProjectManagement.Application.Interfaces;

public interface IOrganizationMemberService
{
    Task<IReadOnlyList<OrganizationMemberResponseDto>?> GetMembersAsync(
        Guid organizationId,
        Guid requestingUserId);

    Task<OrganizationMemberResponseDto> AddMemberAsync(
        Guid organizationId,
        Guid requestingUserId,
        AddOrganizationMemberDto dto);
    Task<OrganizationMemberResponseDto> UpdateMemberAsync(
    Guid organizationId,
    Guid memberId,
    Guid requestingUserId,
    UpdateOrganizationMemberDto dto);

    Task RemoveMemberAsync(
    Guid organizationId,
    Guid memberId);
}
