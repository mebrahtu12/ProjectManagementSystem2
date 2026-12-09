using ProjectManagement.Application.DTOs.TaskWatchers;

namespace ProjectManagement.Application.Interfaces;

public interface ITaskWatcherService
{
    Task<TaskWatcherResponseDto> AddAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId,
        CreateTaskWatcherDto dto);

    Task<IReadOnlyList<TaskWatcherResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId);

    Task RemoveAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId,
        Guid userId);
}
