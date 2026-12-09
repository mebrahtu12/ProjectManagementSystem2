using ProjectManagement.Application.DTOs.TaskStatuses;

namespace ProjectManagement.Application.Interfaces;

public interface ITaskStatusService
{
    Task<TaskStatusResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        CreateTaskStatusDto dto);

    Task<IReadOnlyList<TaskStatusResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId);

    Task<TaskStatusResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid statusId);

    Task<TaskStatusResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid statusId,
        UpdateTaskStatusDto dto);

    Task DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid statusId);
}
