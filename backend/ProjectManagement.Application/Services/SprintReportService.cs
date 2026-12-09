using ProjectManagement.Application.DTOs.SprintReports;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class SprintReportService(
    ISprintReportRepository reportRepository,
    ISprintRepository sprintRepository,
    IProjectRepository projectRepository,
    IUnitOfWork unitOfWork) : ISprintReportService
{
    public async Task<SprintReportResponseDto> GenerateAsync(
        Guid organizationId,
        Guid projectId,
        Guid sprintId)
    {
        await GetSprintAsync(organizationId, projectId, sprintId);

        var totals =
            await reportRepository.CalculatePointsAsync(sprintId);

        var report = new SprintReport
        {
            Id = Guid.NewGuid(),
            SprintId = sprintId,
            CommittedPoints = totals.CommittedPoints,
            CompletedPoints = totals.CompletedPoints,
            Velocity = totals.CompletedPoints,
            GeneratedAt = DateTimeOffset.UtcNow
        };

        await reportRepository.AddAsync(report);
        await unitOfWork.SaveChangesAsync();

        return MapToResponse(report);
    }

    public async Task<IReadOnlyList<SprintReportResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId,
        Guid sprintId)
    {
        await GetSprintAsync(organizationId, projectId, sprintId);

        var reports =
            await reportRepository.GetBySprintIdAsync(sprintId);

        return reports.Select(MapToResponse).ToList();
    }

    public async Task<SprintReportResponseDto> GetLatestAsync(
        Guid organizationId,
        Guid projectId,
        Guid sprintId)
    {
        await GetSprintAsync(organizationId, projectId, sprintId);

        var report =
            await reportRepository.GetLatestBySprintIdAsync(sprintId);

        if (report is null)
        {
            throw new KeyNotFoundException(
                "No sprint report has been generated yet.");
        }

        return MapToResponse(report);
    }

    private async Task<Sprint> GetSprintAsync(
        Guid organizationId,
        Guid projectId,
        Guid sprintId)
    {
        var project =
            await projectRepository.GetByIdAndOrganizationAsync(
                organizationId,
                projectId);

        if (project is null)
        {
            throw new KeyNotFoundException("Project not found.");
        }

        var sprint =
            await sprintRepository.GetByIdAndProjectAsync(
                projectId,
                sprintId);

        if (sprint is null)
        {
            throw new KeyNotFoundException("Sprint not found.");
        }

        return sprint;
    }

    private static SprintReportResponseDto MapToResponse(
        SprintReport report)
    {
        return new SprintReportResponseDto
        {
            Id = report.Id,
            SprintId = report.SprintId,
            CommittedPoints = report.CommittedPoints,
            CompletedPoints = report.CompletedPoints,
            Velocity = report.Velocity,
            GeneratedAt = report.GeneratedAt
        };
    }
}
