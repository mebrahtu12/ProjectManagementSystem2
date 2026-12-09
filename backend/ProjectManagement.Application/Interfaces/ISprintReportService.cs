using ProjectManagement.Application.DTOs.SprintReports;

namespace ProjectManagement.Application.Interfaces;

public interface ISprintReportService
{
    Task<SprintReportResponseDto> GenerateAsync(
        Guid organizationId,
        Guid projectId,
        Guid sprintId);

    Task<IReadOnlyList<SprintReportResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId,
        Guid sprintId);

    Task<SprintReportResponseDto> GetLatestAsync(
        Guid organizationId,
        Guid projectId,
        Guid sprintId);
}
