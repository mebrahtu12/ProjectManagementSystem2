using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Infrastructure.Data;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Infrastructure.Repositories;

public class CustomFieldValueRepository(AppDbContext context)
    : ICustomFieldValueRepository
{
    public async Task AddAsync(CustomFieldValue value)
    {
        await context.CustomFieldValues.AddAsync(value);
    }

    public async Task<IReadOnlyList<CustomFieldValue>> GetByTaskIdAsync(
        Guid taskId)
    {
        return await context.CustomFieldValues
            .AsNoTracking()
            .Where(v => v.TaskId == taskId)
            .OrderBy(v => v.FieldDefinitionId)
            .ToListAsync();
    }

    public async Task<CustomFieldValue?> GetByTaskAndDefinitionAsync(
        Guid taskId,
        Guid definitionId)
    {
        return await context.CustomFieldValues.FirstOrDefaultAsync(v =>
            v.TaskId == taskId &&
            v.FieldDefinitionId == definitionId);
    }

    public Task RemoveAsync(CustomFieldValue value)
    {
        context.CustomFieldValues.Remove(value);
        return Task.CompletedTask;
    }
}
