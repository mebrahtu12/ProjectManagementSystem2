
using ProjectManagement.Application.DTOs.Sprints;

namespace ProjectManagement.Application.Interfaces;

public interface ISprintTaskService
{
    Task<SprintTaskResponseDto> AssignAsync(
        Guid organizationId,
        Guid projectId,
        Guid sprintId,
        Guid taskId);

    Task<IReadOnlyList<SprintTaskResponseDto>> GetTasksAsync(
        Guid organizationId,
        Guid projectId,
        Guid sprintId);

    Task RemoveAsync(
        Guid organizationId,
        Guid projectId,
        Guid sprintId,
        Guid taskId);
}
