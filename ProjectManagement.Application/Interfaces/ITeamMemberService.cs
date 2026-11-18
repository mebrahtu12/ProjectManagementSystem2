
using ProjectManagement.Application.DTOs.TeamMembers;

namespace ProjectManagement.Application.Interfaces;

public interface ITeamMemberService
{
    Task<IReadOnlyList<TeamMemberResponseDto>> GetMembersAsync(
        Guid organizationId,
        Guid teamId);

    Task<TeamMemberResponseDto> AddMemberAsync(
        Guid organizationId,
        Guid teamId,
        CreateTeamMemberDto dto);

    Task<TeamMemberResponseDto> UpdateMemberAsync(
        Guid organizationId,
        Guid teamId,
        Guid memberId,
        UpdateTeamMemberDto dto);

    Task RemoveMemberAsync(
        Guid organizationId,
        Guid teamId,
        Guid memberId);

    Task<TeamMemberResponseDto> ReactivateMemberAsync(
        Guid organizationId,
        Guid teamId,
        Guid memberId);
}
