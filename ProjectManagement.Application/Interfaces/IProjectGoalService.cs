using ProjectManagement.Application.DTOs.ProjectGoals;

namespace ProjectManagement.Application.Interfaces;

public interface IProjectGoalService
{
    Task<ProjectGoalResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        CreateProjectGoalDto dto);

    Task<IReadOnlyList<ProjectGoalResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId);

    Task<ProjectGoalResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid goalId);

    Task<ProjectGoalResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid goalId,
        UpdateProjectGoalDto dto);

    Task DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid goalId);
}
