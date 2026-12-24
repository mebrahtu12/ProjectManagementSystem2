
using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;
using ProjectManagement.Infrastructure.Data;

namespace ProjectManagement.Infrastructure.Repositories;

public class TeamMemberRepository(AppDbContext context)
    : ITeamMemberRepository
{
    public async Task AddAsync(TeamMember member)
    {
        await context.TeamMembers.AddAsync(member);
    }

    public async Task<IReadOnlyList<TeamMember>> GetByTeamIdAsync(
        Guid organizationId,
        Guid teamId)
    {
        return await context.TeamMembers
            .AsNoTracking()
            .Where(member =>
                member.OrganizationId == organizationId &&
                member.TeamId == teamId)
            .OrderBy(member => member.JoinedAt)
            .ToListAsync();
    }

    public async Task<TeamMember?> GetByIdAndTeamAsync(
        Guid organizationId,
        Guid teamId,
        Guid memberId)
    {
        return await context.TeamMembers
            .FirstOrDefaultAsync(member =>
                member.Id == memberId &&
                member.OrganizationId == organizationId &&
                member.TeamId == teamId);
    }

    public async Task<TeamMember?> GetByTeamAndUserAsync(
        Guid teamId,
        Guid userId)
    {
        return await context.TeamMembers
            .FirstOrDefaultAsync(member =>
                member.TeamId == teamId &&
                member.UserId == userId);
    }

    public Task RemoveAsync(TeamMember member)
    {
        context.TeamMembers.Remove(member);
        return Task.CompletedTask;
    }

    public async Task<TeamMember?> GetActiveLeadByTeamIdAsync(
        Guid teamId)
    {
        return await context.TeamMembers
            .FirstOrDefaultAsync(member =>
                member.TeamId == teamId &&
                member.Role == "Lead" &&
                member.Status == "Active");
    }
}
