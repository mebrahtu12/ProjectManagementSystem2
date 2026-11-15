
using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Infrastructure.Data;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Infrastructure.Repositories;

public class OrganizationRepository(AppDbContext context)
    : IOrganizationRepository
{
    public async Task<Organization?> GetByIdAsync(Guid id) =>
        await context.Organizations.FindAsync(id);

    public async Task<Organization?> GetBySlugAsync(string slug) =>
        await context.Organizations.FirstOrDefaultAsync(o => o.Slug == slug);

    public async Task AddAsync(Organization organization) =>
        await context.Organizations.AddAsync(organization);

    public Task UpdateAsync(Organization organization)
    {
        context.Organizations.Update(organization);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Organization organization)
    {
        context.Organizations.Remove(organization);
        return Task.CompletedTask;
    }
}
