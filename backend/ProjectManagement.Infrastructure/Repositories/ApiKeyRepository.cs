using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Infrastructure.Data;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Infrastructure.Repositories;

public class ApiKeyRepository(AppDbContext context)
    : IApiKeyRepository
{
    public async Task AddAsync(ApiKey apiKey)
    {
        await context.ApiKeys.AddAsync(apiKey);
    }

    public async Task<IReadOnlyList<ApiKey>> GetByOrganizationIdAsync(
        Guid organizationId)
    {
        return await context.ApiKeys
            .AsNoTracking()
            .Where(k => k.OrganizationId == organizationId)
            .OrderByDescending(k => k.ExpiresAt)
            .ToListAsync();
    }

    public async Task<ApiKey?> GetByIdAndOrganizationAsync(
        Guid organizationId,
        Guid apiKeyId)
    {
        return await context.ApiKeys.FirstOrDefaultAsync(
            k => k.Id == apiKeyId &&
                 k.OrganizationId == organizationId);
    }

    public Task<bool> ExistsByNameAsync(
        Guid organizationId,
        string name)
    {
        return context.ApiKeys.AnyAsync(k =>
            k.OrganizationId == organizationId &&
            k.Name.ToLower() == name.Trim().ToLower());
    }

    public Task RemoveAsync(ApiKey apiKey)
    {
        context.ApiKeys.Remove(apiKey);
        return Task.CompletedTask;
    }
}
