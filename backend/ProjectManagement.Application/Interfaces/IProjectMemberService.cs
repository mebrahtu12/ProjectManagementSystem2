
using ProjectManagement.Application.DTOs.ProjectMembers;

namespace ProjectManagement.Application.Interfaces;

public interface IProjectMemberService
{
    Task<IReadOnlyList<ProjectMemberResponseDto>> GetMembersAsync(
        Guid organizationId,
        Guid projectId);

    Task<ProjectMemberResponseDto> AddMemberAsync(
        Guid organizationId,
        Guid projectId,
        Guid requesterId,
        AddProjectMemberDto dto);

    Task<ProjectMemberResponseDto> UpdateMemberAsync(
        Guid organizationId,
        Guid projectId,
        Guid memberId,
        Guid requesterId,
        UpdateProjectMemberDto dto);

    Task RemoveMemberAsync(
        Guid organizationId,
        Guid projectId,
        Guid memberId,
        Guid requesterId);
}
