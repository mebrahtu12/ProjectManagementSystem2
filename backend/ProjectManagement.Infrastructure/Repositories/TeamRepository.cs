
using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Infrastructure.Data;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Infrastructure.Repositories;

public class TeamRepository(AppDbContext context)
    : ITeamRepository
{
    public async Task AddAsync(Team team)
    {
        await context.Teams.AddAsync(team);
    }

    public Task RemoveAsync(Team team)
    {
        context.Teams.Remove(team);
        return Task.CompletedTask;
    }

    public async Task<IReadOnlyList<Team>> GetByOrganizationIdAsync(
        Guid organizationId)
    {
        return await context.Teams
            .AsNoTracking()
            .Where(team =>
                team.OrganizationId == organizationId)
            .OrderBy(team => team.CreatedAt)
            .ToListAsync();
    }

    public async Task<Team?> GetByIdAndOrganizationAsync(
        Guid organizationId,
        Guid teamId)
    {
        return await context.Teams
            .FirstOrDefaultAsync(team =>
                team.Id == teamId &&
                team.OrganizationId == organizationId);
    }

    public async Task<bool> ExistsByNameAsync(
        Guid organizationId,
        string name,
        Guid? excludeTeamId = null)
    {
        var normalizedName = name.Trim().ToLower();

        return await context.Teams.AnyAsync(team =>
            team.OrganizationId == organizationId &&
            team.Name.ToLower() == normalizedName &&
            (!excludeTeamId.HasValue ||
             team.Id != excludeTeamId.Value));
    }
}
