
using ProjectManagement.Application.DTOs.TeamMembers;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class TeamMemberService(
    ITeamMemberRepository teamMemberRepository,
    ITeamRepository teamRepository,
    IOrganizationMemberRepository organizationMemberRepository,
    IUserRepository userRepository,
    IUnitOfWork unitOfWork)
    : ITeamMemberService
{
    private static TeamMemberResponseDto Map(TeamMember member)
    {
        return new TeamMemberResponseDto
        {
            Id = member.Id,
            OrganizationId = member.OrganizationId,
            TeamId = member.TeamId,
            UserId = member.UserId,
            Role = member.Role,
            Status = member.Status,
            JoinedAt = member.JoinedAt
        };
    }

    private async Task EnsureTeamExistsAsync(
        Guid organizationId,
        Guid teamId)
    {
        var team = await teamRepository
            .GetByIdAndOrganizationAsync(organizationId, teamId);

        if (team is null)
            throw new KeyNotFoundException("Team not found.");

        if (team.Status != "Active")
            throw new InvalidOperationException(
                "Members cannot be managed in an inactive team.");
    }

    private async Task EnsureOrganizationMemberAsync(
        Guid organizationId,
        Guid userId)
    {
        var membership = await organizationMemberRepository
            .GetByOrganizationAndUserAsync(organizationId, userId);

        if (membership is null)
            throw new InvalidOperationException(
                "The user must be an active member of this organization.");
    }

    private async Task AssignLeadAsync(
        Guid teamId,
        Guid newLeadId)
    {
        var currentLead = await teamMemberRepository
            .GetActiveLeadByTeamIdAsync(teamId);

        if (currentLead is not null &&
            currentLead.Id != newLeadId)
        {
            currentLead.Role = "Member";
        }
    }

    public async Task<IReadOnlyList<TeamMemberResponseDto>>
        GetMembersAsync(Guid organizationId, Guid teamId)
    {
        await EnsureTeamExistsAsync(organizationId, teamId);

        var members = await teamMemberRepository
            .GetByTeamIdAsync(organizationId, teamId);

        return members.Select(Map).ToList();
    }

    public async Task<TeamMemberResponseDto> AddMemberAsync(
        Guid organizationId,
        Guid teamId,
        CreateTeamMemberDto dto)
    {
        await EnsureTeamExistsAsync(organizationId, teamId);

        var user = await userRepository.GetByEmailAsync(
            dto.Email.Trim());

        if (user is null)
            throw new KeyNotFoundException(
                "No user was found with this email address.");

        await EnsureOrganizationMemberAsync(
            organizationId,
            user.Id);

        var existing = await teamMemberRepository
            .GetByTeamAndUserAsync(teamId, user.Id);

        if (existing is not null)
        {
            if (existing.Status == "Active")
                throw new InvalidOperationException(
                    "This user is already a member of this team.");

            // Reactivate the existing record instead of creating
            // another record because TeamId + UserId is unique.
            existing.OrganizationId = organizationId;
            existing.Status = "Active";
            existing.Role = dto.Role;
            existing.JoinedAt = DateTimeOffset.UtcNow;

            if (existing.Role == "Lead")
                await AssignLeadAsync(teamId, existing.Id);

            await unitOfWork.SaveChangesAsync();

            return Map(existing);
        }

        var member = new TeamMember
        {
            OrganizationId = organizationId,
            TeamId = teamId,
            UserId = user.Id,
            Role = dto.Role,
            Status = "Active",
            JoinedAt = DateTimeOffset.UtcNow
        };

        if (member.Role == "Lead")
            await AssignLeadAsync(teamId, member.Id);

        await teamMemberRepository.AddAsync(member);
        await unitOfWork.SaveChangesAsync();

        return Map(member);
    }

    public async Task<TeamMemberResponseDto> UpdateMemberAsync(
        Guid organizationId,
        Guid teamId,
        Guid memberId,
        UpdateTeamMemberDto dto)
    {
        await EnsureTeamExistsAsync(organizationId, teamId);

        var member = await teamMemberRepository
            .GetByIdAndTeamAsync(organizationId, teamId, memberId);

        if (member is null)
            throw new KeyNotFoundException(
                "Team member not found.");

        if (dto.Role is null && dto.Status is null)
            throw new InvalidOperationException(
                "Provide at least one field to update.");

        if (dto.Status == "Active")
        {
            await EnsureOrganizationMemberAsync(
                organizationId,
                member.UserId);
        }

        if (dto.Role is not null)
            member.Role = dto.Role;

        if (dto.Status is not null)
            member.Status = dto.Status;

        if (member.Role == "Lead" && member.Status == "Active")
            await AssignLeadAsync(teamId, member.Id);

        await unitOfWork.SaveChangesAsync();

        return Map(member);
    }

    public async Task RemoveMemberAsync(
        Guid organizationId,
        Guid teamId,
        Guid memberId)
    {
        await EnsureTeamExistsAsync(organizationId, teamId);

        var member = await teamMemberRepository
            .GetByIdAndTeamAsync(organizationId, teamId, memberId);

        if (member is null)
            throw new KeyNotFoundException(
                "Team member not found.");

        if (member.Status == "Inactive")
            throw new InvalidOperationException(
                "This team member is already inactive.");

        member.Status = "Inactive";

        await unitOfWork.SaveChangesAsync();
    }

    public async Task<TeamMemberResponseDto> ReactivateMemberAsync(
        Guid organizationId,
        Guid teamId,
        Guid memberId)
    {
        await EnsureTeamExistsAsync(organizationId, teamId);

        var member = await teamMemberRepository
            .GetByIdAndTeamAsync(organizationId, teamId, memberId);

        if (member is null)
            throw new KeyNotFoundException(
                "Team member not found.");

        if (member.Status == "Active")
            throw new InvalidOperationException(
                "This team member is already active.");

        await EnsureOrganizationMemberAsync(
            organizationId,
            member.UserId);

        member.Status = "Active";

        if (member.Role == "Lead")
            await AssignLeadAsync(teamId, member.Id);

        await unitOfWork.SaveChangesAsync();

        return Map(member);
    }
}

