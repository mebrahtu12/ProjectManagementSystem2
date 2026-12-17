
using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Infrastructure.Data;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Infrastructure.Repositories;

public class MemberRoleRepository(AppDbContext context)
    : IMemberRoleRepository
{
    public async Task AddAsync(MemberRole memberRole)
    {
        await context.MemberRoles.AddAsync(memberRole);
    }

    public async Task<IReadOnlyList<MemberRole>>
        GetByOrganizationMemberIdAsync(Guid organizationMemberId)
    {
        return await context.MemberRoles
            .AsNoTracking()
            .Where(memberRole =>
                memberRole.OrganizationMemberId == organizationMemberId)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<MemberRole>>
        GetByOrganizationMemberIdsAsync(
            IReadOnlyCollection<Guid> organizationMemberIds)
    {
        if (organizationMemberIds.Count == 0)
            return Array.Empty<MemberRole>();

        return await context.MemberRoles
            .AsNoTracking()
            .Where(memberRole =>
                organizationMemberIds.Contains(
                    memberRole.OrganizationMemberId))
            .ToListAsync();
    }

    public async Task RemoveByOrganizationMemberIdAsync(
        Guid organizationMemberId)
    {
        var memberRoles = await context.MemberRoles
            .Where(memberRole =>
                memberRole.OrganizationMemberId == organizationMemberId)
            .ToListAsync();

        context.MemberRoles.RemoveRange(memberRoles);
    }
}
