using ProjectManagement.Application.DTOs.ProjectRetrospectives;

namespace ProjectManagement.Application.Interfaces;

public interface IProjectRetrospectiveService
{
    Task<ProjectRetrospectiveResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        CreateProjectRetrospectiveDto dto);

    Task<IReadOnlyList<ProjectRetrospectiveResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId);

    Task<ProjectRetrospectiveResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid retrospectiveId);

    Task<ProjectRetrospectiveResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid retrospectiveId,
        UpdateProjectRetrospectiveDto dto);

    Task DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid retrospectiveId);
}
