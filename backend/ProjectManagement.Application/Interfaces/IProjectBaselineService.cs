using ProjectManagement.Application.DTOs.BaselineItems;
using ProjectManagement.Application.DTOs.ProjectBaselines;

namespace ProjectManagement.Application.Interfaces;

public interface IProjectBaselineService
{
    Task<ProjectBaselineResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        Guid userId,
        CreateProjectBaselineDto dto);

    Task<IReadOnlyList<ProjectBaselineResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId);

    Task<ProjectBaselineResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid baselineId);

    Task<ProjectBaselineResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid baselineId,
        UpdateProjectBaselineDto dto);

    Task DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid baselineId);

    Task<IReadOnlyList<BaselineItemResponseDto>> GetItemsAsync(
    Guid organizationId,
    Guid projectId,
    Guid baselineId);
}
