
using ProjectManagement.Application.DTOs.ProjectPhases;

namespace ProjectManagement.Application.Interfaces;

public interface IProjectPhaseService
{
    Task<ProjectPhaseResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        CreateProjectPhaseDto dto);

    Task<IReadOnlyList<ProjectPhaseResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId);

    Task<ProjectPhaseResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid phaseId);

    Task<ProjectPhaseResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid phaseId,
        UpdateProjectPhaseDto dto);

    Task DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid phaseId);
}
