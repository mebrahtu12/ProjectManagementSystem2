using ProjectManagement.Application.DTOs.TaskPriorities;

namespace ProjectManagement.Application.Interfaces;

public interface ITaskPriorityService
{
    Task<TaskPriorityResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        CreateTaskPriorityDto dto);

    Task<IReadOnlyList<TaskPriorityResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId);

    Task<TaskPriorityResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid priorityId);

    Task<TaskPriorityResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid priorityId,
        UpdateTaskPriorityDto dto);

    Task DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid priorityId);
}
