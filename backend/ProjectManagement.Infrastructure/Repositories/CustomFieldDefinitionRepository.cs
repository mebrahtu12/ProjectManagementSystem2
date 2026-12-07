using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Infrastructure.Data;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Infrastructure.Repositories;

public class CustomFieldDefinitionRepository(AppDbContext context)
    : ICustomFieldDefinitionRepository
{
    public async Task AddAsync(CustomFieldDefinition definition)
    {
        await context.CustomFieldDefinitions.AddAsync(definition);
    }

    public async Task<IReadOnlyList<CustomFieldDefinition>> GetByProjectIdAsync(
        Guid projectId)
    {
        return await context.CustomFieldDefinitions
            .AsNoTracking()
            .Where(d => d.ProjectId == projectId)
            .OrderBy(d => d.Name)
            .ToListAsync();
    }

    public async Task<CustomFieldDefinition?> GetByIdAndProjectAsync(
        Guid projectId,
        Guid definitionId)
    {
        return await context.CustomFieldDefinitions.FirstOrDefaultAsync(
            d => d.Id == definitionId && d.ProjectId == projectId);
    }

    public async Task<bool> ExistsByNameAsync(
        Guid projectId,
        string name,
        Guid? excludeId = null)
    {
        var normalizedName = name.Trim().ToLower();

        return await context.CustomFieldDefinitions.AnyAsync(d =>
            d.ProjectId == projectId &&
            d.Name.ToLower() == normalizedName &&
            (!excludeId.HasValue || d.Id != excludeId.Value));
    }

    public async Task<bool> HasValuesAsync(Guid definitionId)
    {
        return await context.CustomFieldValues
            .AnyAsync(v => v.FieldDefinitionId == definitionId);
    }

    public Task RemoveAsync(CustomFieldDefinition definition)
    {
        context.CustomFieldDefinitions.Remove(definition);
        return Task.CompletedTask;
    }
}
