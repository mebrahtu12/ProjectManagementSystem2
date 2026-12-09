using ProjectManagement.Application.DTOs.BoardColumns;

namespace ProjectManagement.Application.Interfaces;

public interface IBoardColumnService
{
    Task<BoardColumnResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        Guid boardId,
        CreateBoardColumnDto dto);

    Task<IReadOnlyList<BoardColumnResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId,
        Guid boardId);

    Task<BoardColumnResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid boardId,
        Guid columnId,
        UpdateBoardColumnDto dto);

    Task DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid boardId,
        Guid columnId);
}
