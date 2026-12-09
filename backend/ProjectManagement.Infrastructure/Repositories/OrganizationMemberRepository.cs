
using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Infrastructure.Data;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Infrastructure.Repositories;

public class OrganizationMemberRepository(AppDbContext context)
    : IOrganizationMemberRepository
{
    public async Task<bool> IsMemberAsync(
        Guid organizationId,
        Guid userId)
    {
        return await context.OrganizationMembers.AnyAsync(member =>
            member.OrganizationId == organizationId &&
            member.UserId == userId &&
            member.Status == "Active");
    }

    public async Task<IReadOnlyList<OrganizationMember>>
        GetByOrganizationIdAsync(Guid organizationId)
    {
        return await context.OrganizationMembers
            .AsNoTracking()
            .Include(member => member.User)
            .Where(member =>
                member.OrganizationId == organizationId &&
                member.Status == "Active")
            .OrderBy(member => member.JoinedAt)
            .ToListAsync();
    }

    public async Task<OrganizationMember?> GetByOrganizationAndUserAsync(
        Guid organizationId,
        Guid userId)
    {
        return await context.OrganizationMembers
            .AsNoTracking()
            .FirstOrDefaultAsync(member =>
                member.OrganizationId == organizationId &&
                member.UserId == userId &&
                member.Status == "Active");
    }

    public async Task<OrganizationMember?>
        GetAnyByOrganizationAndUserAsync(
            Guid organizationId,
            Guid userId)
    {
        return await context.OrganizationMembers
            .FirstOrDefaultAsync(member =>
                member.OrganizationId == organizationId &&
                member.UserId == userId);
    }

    public async Task AddAsync(OrganizationMember member)
    {
        await context.OrganizationMembers.AddAsync(member);
    }

    public async Task<OrganizationMember?>
    GetByIdAndOrganizationAsync(
        Guid organizationId,
        Guid memberId)
    {
        return await context.OrganizationMembers
            .Include(member => member.User)
            .FirstOrDefaultAsync(member =>
                member.Id == memberId &&
                member.OrganizationId == organizationId);
    }
}
