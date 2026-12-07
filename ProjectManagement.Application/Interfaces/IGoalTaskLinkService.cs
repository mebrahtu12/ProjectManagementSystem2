using ProjectManagement.Application.DTOs.GoalTaskLinks;

namespace ProjectManagement.Application.Interfaces;

public interface IGoalTaskLinkService
{
    Task<GoalTaskLinkResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        CreateGoalTaskLinkDto dto);

    Task<IReadOnlyList<GoalTaskLinkResponseDto>> GetByGoalAsync(
        Guid organizationId,
        Guid projectId,
        Guid goalId);

    Task<GoalTaskLinkResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid goalId,
        Guid linkId,
        UpdateGoalTaskLinkDto dto);

    Task DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid goalId,
        Guid linkId);
}
