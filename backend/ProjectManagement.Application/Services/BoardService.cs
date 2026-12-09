using ProjectManagement.Application.DTOs.Boards;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class BoardService(
    IBoardRepository boardRepository,
    IProjectRepository projectRepository,
    IUnitOfWork unitOfWork) : IBoardService
{
    public async Task<BoardResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        CreateBoardDto dto)
    {
        await EnsureProjectCanBeModifiedAsync(
            organizationId, projectId);

        var name = dto.Name.Trim();

        if (await boardRepository.ExistsByNameAsync(projectId, name))
        {
            throw new InvalidOperationException(
                "A board with this name already exists.");
        }

        var board = new Board
        {
            Id = Guid.NewGuid(),
            ProjectId = projectId,
            Name = name,
            BoardType = NormalizeBoardType(dto.BoardType)
        };

        await boardRepository.AddAsync(board);
        await unitOfWork.SaveChangesAsync();

        return Map(board);
    }

    public async Task<IReadOnlyList<BoardResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId)
    {
        await EnsureProjectExistsAsync(organizationId, projectId);

        var boards = await boardRepository.GetByProjectIdAsync(projectId);

        return boards.Select(Map).ToList();
    }

    public async Task<BoardResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid boardId)
    {
        await EnsureProjectExistsAsync(organizationId, projectId);

        var board = await boardRepository.GetByIdAndProjectAsync(
            projectId, boardId)
            ?? throw new KeyNotFoundException("Board not found.");

        return Map(board);
    }

    public async Task<BoardResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid boardId,
        UpdateBoardDto dto)
    {
        await EnsureProjectCanBeModifiedAsync(
            organizationId, projectId);

        var board = await boardRepository.GetByIdAndProjectAsync(
            projectId, boardId)
            ?? throw new KeyNotFoundException("Board not found.");

        if (dto.Name is not null)
        {
            var name = dto.Name.Trim();

            if (name.Length < 2 || name.Length > 100)
            {
                throw new ArgumentException(
                    "Board name must contain between 2 and 100 characters.");
            }

            if (await boardRepository.ExistsByNameAsync(
                projectId, name, boardId))
            {
                throw new InvalidOperationException(
                    "A board with this name already exists.");
            }

            board.Name = name;
        }

        if (dto.BoardType is not null)
        {
            board.BoardType = NormalizeBoardType(dto.BoardType);
        }

        await unitOfWork.SaveChangesAsync();

        return Map(board);
    }

    public async Task DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid boardId)
    {
        await EnsureProjectCanBeModifiedAsync(
            organizationId, projectId);

        var board = await boardRepository.GetByIdAndProjectAsync(
            projectId, boardId)
            ?? throw new KeyNotFoundException("Board not found.");

        if (await boardRepository.HasTasksAsync(boardId) ||
            await boardRepository.HasColumnsAsync(boardId))
        {
            throw new InvalidOperationException(
                "Remove the board's tasks and columns before deleting the board.");
        }

        await boardRepository.RemoveAsync(board);
        await unitOfWork.SaveChangesAsync();
    }

    private async Task EnsureProjectExistsAsync(
        Guid organizationId,
        Guid projectId)
    {
        var project = await projectRepository.GetByIdAndOrganizationAsync(
            organizationId, projectId);

        if (project is null)
        {
            throw new KeyNotFoundException("Project not found.");
        }
    }

    private async Task EnsureProjectCanBeModifiedAsync(
        Guid organizationId,
        Guid projectId)
    {
        var project = await projectRepository.GetByIdAndOrganizationAsync(
            organizationId, projectId);

        if (project is null)
        {
            throw new KeyNotFoundException("Project not found.");
        }

        if (project.Status.Equals("Completed", StringComparison.OrdinalIgnoreCase) ||
            project.Status.Equals("Archived", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Boards cannot be modified in a completed or archived project.");
        }
    }

    private static string NormalizeBoardType(string type)
    {
        var value = type.Trim();

        if (string.IsNullOrWhiteSpace(value) || value.Length > 50)
        {
            throw new ArgumentException("A valid board type is required.");
        }

        return value;
    }

    private static BoardResponseDto Map(Board board)
    {
        return new BoardResponseDto
        {
            Id = board.Id,
            ProjectId = board.ProjectId,
            Name = board.Name,
            BoardType = board.BoardType
        };
    }
}
