using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;
using ProjectManagement.Infrastructure.Data;

namespace ProjectManagement.Infrastructure.Repositories;

public class BaselineItemRepository(AppDbContext context)
    : IBaselineItemRepository
{
    public async Task AddRangeAsync(
        IEnumerable<BaselineItem> items)
    {
        await context.BaselineItems.AddRangeAsync(items);
    }

    public async Task<IReadOnlyList<BaselineItem>> GetByBaselineIdAsync(
        Guid baselineId)
    {
        return await context.BaselineItems
            .AsNoTracking()
            .Where(item => item.BaselineId == baselineId)
            .OrderBy(item => item.PlannedStart)
            .ToListAsync();
    }

    public Task RemoveByBaselineIdAsync(Guid baselineId)
    {
        return context.BaselineItems
            .Where(item => item.BaselineId == baselineId)
            .ExecuteDeleteAsync();
    }
}
