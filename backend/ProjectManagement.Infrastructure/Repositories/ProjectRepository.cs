
using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;
using ProjectManagement.Infrastructure.Data;

namespace ProjectManagement.Infrastructure.Repositories;

public class ProjectRepository(AppDbContext context)
    : IProjectRepository
{
    public async Task AddAsync(Project project)
    {
        await context.Projects.AddAsync(project);
    }

    public async Task<IReadOnlyList<Project>>
        GetByOrganizationIdAsync(Guid organizationId)
    {
        return await context.Projects
            .AsNoTracking()
            .Where(p => p.OrganizationId == organizationId)
            .OrderByDescending(p => p.StartDate)
            .ToListAsync();
    }

    public async Task<Project?> GetByIdAndOrganizationAsync(
        Guid organizationId,
        Guid projectId)
    {
        return await context.Projects.FirstOrDefaultAsync(
            p => p.Id == projectId &&
                 p.OrganizationId == organizationId);
    }

    public async Task<bool> ExistsByKeyAsync(
        Guid organizationId,
        string key,
        Guid? excludeProjectId = null)
    {
        return await context.Projects.AnyAsync(p =>
            p.OrganizationId == organizationId &&
            p.Key.ToLower() == key.Trim().ToLower() &&
            (!excludeProjectId.HasValue ||
             p.Id != excludeProjectId.Value));
    }
}
