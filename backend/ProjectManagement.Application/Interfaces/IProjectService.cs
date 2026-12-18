
using ProjectManagement.Application.DTOs.Projects;

namespace ProjectManagement.Application.Interfaces;

public interface IProjectService
{
    Task<ProjectResponseDto> CreateAsync(
        Guid organizationId,
        Guid ownerId,
        CreateProjectDto dto);

    Task<IReadOnlyList<ProjectResponseDto>> GetAllAsync(
        Guid organizationId);

    Task<ProjectResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid projectId);

    Task<ProjectResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        UpdateProjectDto dto);

    Task ArchiveAsync(
        Guid organizationId,
        Guid projectId);
        Task<ProjectResponseDto> RestoreAsync(Guid organizationId, Guid projectId);
}
