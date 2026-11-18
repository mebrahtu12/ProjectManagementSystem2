
using ProjectManagement.Application.DTOs.Sprints;

namespace ProjectManagement.Application.Interfaces;

public interface ISprintService
{
    Task<SprintResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        CreateSprintDto dto);

    Task<IReadOnlyList<SprintResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId);

    Task<SprintResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid sprintId);

    Task<SprintResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid sprintId,
        UpdateSprintDto dto);

    Task<SprintResponseDto> UpdateStatusAsync(
        Guid organizationId,
        Guid projectId,
        Guid sprintId,
        UpdateSprintStatusDto dto);

    Task DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid sprintId);
}

