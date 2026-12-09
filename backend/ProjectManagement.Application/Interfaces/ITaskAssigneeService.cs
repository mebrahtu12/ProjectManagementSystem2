using ProjectManagement.Application.DTOs.TaskAssignees;

namespace ProjectManagement.Application.Interfaces;

public interface ITaskAssigneeService
{
    Task<TaskAssigneeResponseDto> AddAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId,
        CreateTaskAssigneeDto dto);

    Task<IReadOnlyList<TaskAssigneeResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId);

    Task RemoveAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId,
        Guid assigneeId);
}
