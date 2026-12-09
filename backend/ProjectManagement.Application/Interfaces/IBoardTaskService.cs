using ProjectManagement.Application.DTOs.BoardTasks;

namespace ProjectManagement.Application.Interfaces;

public interface IBoardTaskService
{
    Task<BoardTaskResponseDto> AddAsync(
        Guid organizationId,
        Guid projectId,
        Guid boardId,
        AddBoardTaskDto dto);

    Task<IReadOnlyList<BoardTaskResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId,
        Guid boardId);

    Task<BoardTaskResponseDto> MoveAsync(
        Guid organizationId,
        Guid projectId,
        Guid boardId,
        Guid taskId,
        MoveBoardTaskDto dto);

    Task RemoveAsync(
        Guid organizationId,
        Guid projectId,
        Guid boardId,
        Guid taskId);
}
