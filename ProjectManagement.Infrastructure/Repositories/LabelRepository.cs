
using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Infrastructure.Data;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Infrastructure.Repositories;

public class LabelRepository(AppDbContext context) : ILabelRepository
{
    public async Task AddAsync(Label label)
    {
        await context.Labels.AddAsync(label);
    }

    public async Task<IReadOnlyList<Label>> GetByProjectIdAsync(
        Guid projectId)
    {
        return await context.Labels
            .AsNoTracking()
            .Where(l => l.ProjectId == projectId)
            .OrderBy(l => l.Name)
            .ToListAsync();
    }

    public async Task<Label?> GetByIdAndProjectAsync(
        Guid projectId,
        Guid labelId)
    {
        return await context.Labels.FirstOrDefaultAsync(l =>
            l.ProjectId == projectId &&
            l.Id == labelId);
    }

    public async Task<bool> ExistsByNameAsync(
        Guid projectId,
        string name,
        Guid? excludeLabelId = null)
    {
        var normalizedName = name.Trim().ToLower();

        return await context.Labels.AnyAsync(l =>
            l.ProjectId == projectId &&
            l.Name.ToLower() == normalizedName &&
            (!excludeLabelId.HasValue ||
             l.Id != excludeLabelId.Value));
    }

    public async Task<bool> HasAssignmentsAsync(Guid labelId)
    {
        return await context.TaskLabels.AnyAsync(
            tl => tl.LabelId == labelId);
    }

    public Task RemoveAsync(Label label)
    {
        context.Labels.Remove(label);
        return Task.CompletedTask;
    }
}

