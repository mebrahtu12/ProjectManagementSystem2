
using ProjectManagement.Application.DTOs.Tasks;

namespace ProjectManagement.Application.Interfaces;

public interface ITaskService
{
    Task<TaskResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        Guid reporterId,
        CreateTaskDto dto);

    Task<IReadOnlyList<TaskResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId);

    Task<TaskResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId);

Task<TaskResponseDto> UpdateAsync(
    Guid organizationId,
    Guid projectId,
    Guid taskId,
    Guid requesterId,
    UpdateTaskDto dto);

Task<TaskResponseDto> UpdateProgressAsync(
    Guid organizationId,
    Guid projectId,
    Guid taskId,
    Guid requesterId,
    UpdateTaskProgressDto dto);
Task DeleteAsync(
    Guid organizationId,
    Guid projectId,
    Guid taskId,
    Guid requesterId);
}
