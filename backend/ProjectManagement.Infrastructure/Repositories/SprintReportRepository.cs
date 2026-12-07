using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;
using ProjectManagement.Infrastructure.Data;

namespace ProjectManagement.Infrastructure.Repositories;

public class SprintReportRepository(AppDbContext context)
    : ISprintReportRepository
{
    public async Task AddAsync(SprintReport report)
    {
        await context.SprintReports.AddAsync(report);
    }

    public async Task<IReadOnlyList<SprintReport>> GetBySprintIdAsync(
        Guid sprintId)
    {
        return await context.SprintReports
            .AsNoTracking()
            .Where(r => r.SprintId == sprintId)
            .OrderByDescending(r => r.GeneratedAt)
            .ToListAsync();
    }

    public async Task<SprintReport?> GetLatestBySprintIdAsync(
        Guid sprintId)
    {
        return await context.SprintReports
            .AsNoTracking()
            .Where(r => r.SprintId == sprintId)
            .OrderByDescending(r => r.GeneratedAt)
            .FirstOrDefaultAsync();
    }

    public async Task<(decimal CommittedPoints, decimal CompletedPoints)>
        CalculatePointsAsync(Guid sprintId)
    {
        var assignedTasks = await (
            from sprintTask in context.SprintTasks
            join task in context.Tasks
                on sprintTask.TaskId equals task.Id
            join status in context.TaskStatuses
                on task.StatusId equals status.Id
            where sprintTask.SprintId == sprintId
            select new
            {
                task.Estimate,
                status.Category
            }
        ).ToListAsync();

        decimal committedPoints =
            assignedTasks.Sum(t => t.Estimate);

        decimal completedPoints =
            assignedTasks
                .Where(t => string.Equals(
                    t.Category,
                    "Done",
                    StringComparison.OrdinalIgnoreCase))
                .Sum(t => t.Estimate);

        return (committedPoints, completedPoints);
    }
}
