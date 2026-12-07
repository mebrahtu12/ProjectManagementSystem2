using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Infrastructure.Data;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Infrastructure.Repositories;

public class SavedViewRepository(AppDbContext context)
    : ISavedViewRepository
{
    public async Task AddAsync(SavedView savedView)
    {
        await context.SavedViews.AddAsync(savedView);
    }

    public async Task<IReadOnlyList<SavedView>> GetAccessibleViewsAsync(
        Guid projectId,
        Guid userId)
    {
        return await context.SavedViews
            .AsNoTracking()
            .Where(v =>
                v.ProjectId == projectId &&
                (v.OwnerId == userId || v.IsShared))
            .OrderBy(v => v.Name)
            .ToListAsync();
    }

    public async Task<SavedView?> GetByIdAsync(Guid savedViewId)
    {
        return await context.SavedViews.FirstOrDefaultAsync(
            v => v.Id == savedViewId);
    }

    public async Task<bool> ExistsByNameAsync(
        Guid projectId,
        Guid ownerId,
        string name,
        Guid? excludeId = null)
    {
        return await context.SavedViews.AnyAsync(v =>
            v.ProjectId == projectId &&
            v.OwnerId == ownerId &&
            v.Name.ToLower() == name.Trim().ToLower() &&
            (!excludeId.HasValue || v.Id != excludeId.Value));
    }

    public Task RemoveAsync(SavedView savedView)
    {
        context.SavedViews.Remove(savedView);
        return Task.CompletedTask;
    }
}
