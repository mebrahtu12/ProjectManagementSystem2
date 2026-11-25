using ProjectManagement.Application.DTOs.Boards;

namespace ProjectManagement.Application.Interfaces;

public interface IBoardService
{
    Task<BoardResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        CreateBoardDto dto);

    Task<IReadOnlyList<BoardResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId);

    Task<BoardResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid boardId);

    Task<BoardResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid boardId,
        UpdateBoardDto dto);

    Task DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid boardId);
}
