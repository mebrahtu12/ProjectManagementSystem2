using ProjectManagement.Application.DTOs.Organizations;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Application.Services;

public class OrganizationMemberService(
    IOrganizationMemberRepository memberRepository)
    : IOrganizationMemberService
{
    public async Task<IReadOnlyList<OrganizationMemberResponseDto>?>
        GetMembersAsync(
            Guid organizationId,
            Guid requestingUserId)
    {
        // Check whether the requesting user is an active member.
        var isMember = await memberRepository.IsMemberAsync(
            organizationId,
            requestingUserId);

        if (!isMember)
        {
            return null;
        }

        // Retrieve organization members.
        var members = await memberRepository
            .GetByOrganizationIdAsync(organizationId);

        // Map entities to response DTOs.
        return members.Select(member =>
            new OrganizationMemberResponseDto
            {
                Id = member.Id,
                UserId = member.UserId,
                FullName = member.User.FullName,
                Email = member.User.Email,
                Status = member.Status,
                JoinedAt = member.JoinedAt
            }).ToList();
    }
}