
using ProjectManagement.Application.DTOs.ProjectDeliverables;

namespace ProjectManagement.Application.Interfaces;

public interface IProjectDeliverableService
{
    Task<ProjectDeliverableResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        Guid milestoneId,
        CreateProjectDeliverableDto dto);

    Task<IReadOnlyList<ProjectDeliverableResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId,
        Guid milestoneId);

    Task<ProjectDeliverableResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid milestoneId,
        Guid deliverableId);

    Task<ProjectDeliverableResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid milestoneId,
        Guid deliverableId,
        UpdateProjectDeliverableDto dto);

    Task DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid milestoneId,
        Guid deliverableId);
}

