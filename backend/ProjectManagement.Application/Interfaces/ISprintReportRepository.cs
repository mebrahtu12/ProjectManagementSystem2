using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface ISprintReportRepository
{
    Task AddAsync(SprintReport report);

    Task<IReadOnlyList<SprintReport>> GetBySprintIdAsync(
        Guid sprintId);

    Task<SprintReport?> GetLatestBySprintIdAsync(
        Guid sprintId);

    Task<(decimal CommittedPoints, decimal CompletedPoints)>
        CalculatePointsAsync(Guid sprintId);
}
