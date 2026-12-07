
using ProjectManagement.Application.DTOs.ProjectMilestones;

namespace ProjectManagement.Application.Interfaces;

public interface IProjectMilestoneService
{
    Task<ProjectMilestoneResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        CreateProjectMilestoneDto dto);

    Task<IReadOnlyList<ProjectMilestoneResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId);

    Task<ProjectMilestoneResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid milestoneId);

    Task<ProjectMilestoneResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid milestoneId,
        UpdateProjectMilestoneDto dto);

    Task DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid milestoneId);
}
