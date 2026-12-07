using ProjectManagement.Application.DTOs.BoardColumns;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class BoardColumnService(
    IBoardColumnRepository columnRepository,
    IBoardRepository boardRepository,
    ITaskStatusRepository statusRepository,
    IProjectRepository projectRepository,
    IUnitOfWork unitOfWork) : IBoardColumnService
{
    public async Task<BoardColumnResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        Guid boardId,
        CreateBoardColumnDto dto)
    {
        await EnsureBoardCanBeModifiedAsync(
            organizationId, projectId, boardId);

        await EnsureStatusExistsAsync(projectId, dto.StatusId);

        var name = dto.Name.Trim();

        if (await columnRepository.ExistsBySortOrderAsync(
            boardId, dto.SortOrder))
        {
            throw new InvalidOperationException(
                "A column already uses this sort order.");
        }

        var column = new BoardColumn
        {
            Id = Guid.NewGuid(),
            BoardId = boardId,
            StatusId = dto.StatusId,
            Name = name,
            SortOrder = dto.SortOrder,
            WipLimit = dto.WipLimit
        };

        await columnRepository.AddAsync(column);
        await unitOfWork.SaveChangesAsync();

        return Map(column, 0);
    }

    public async Task<IReadOnlyList<BoardColumnResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId,
        Guid boardId)
    {
        await EnsureBoardExistsAsync(
            organizationId, projectId, boardId);

        var columns = await columnRepository.GetByBoardIdAsync(boardId);

        var results = new List<BoardColumnResponseDto>();

        foreach (var column in columns)
        {
            var count = await columnRepository.CountTasksAsync(column.Id);
            results.Add(Map(column, count));
        }

        return results;
    }

    public async Task<BoardColumnResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid boardId,
        Guid columnId,
        UpdateBoardColumnDto dto)
    {
        await EnsureBoardCanBeModifiedAsync(
            organizationId, projectId, boardId);

        var column = await columnRepository.GetByIdAndBoardAsync(
            boardId, columnId)
            ?? throw new KeyNotFoundException("Board column not found.");

        if (dto.Name is not null)
        {
            var name = dto.Name.Trim();

            if (name.Length < 2 || name.Length > 100)
            {
                throw new ArgumentException(
                    "Column name must contain between 2 and 100 characters.");
            }

            column.Name = name;
        }

        if (dto.StatusId.HasValue &&
            dto.StatusId.Value != column.StatusId)
        {
            if (await columnRepository.HasTasksAsync(columnId))
            {
                throw new InvalidOperationException(
                    "You cannot change the status of a column that contains tasks. Move its tasks first.");
            }

            await EnsureStatusExistsAsync(projectId, dto.StatusId.Value);

            column.StatusId = dto.StatusId.Value;
        }

        if (dto.SortOrder.HasValue)
        {
            if (await columnRepository.ExistsBySortOrderAsync(
                boardId, dto.SortOrder.Value, columnId))
            {
                throw new InvalidOperationException(
                    "Another column already uses this sort order.");
            }

            column.SortOrder = dto.SortOrder.Value;
        }

        if (dto.WipLimit.HasValue)
        {
            var currentCount = await columnRepository.CountTasksAsync(columnId);

            if (dto.WipLimit.Value > 0 &&
                dto.WipLimit.Value < currentCount)
            {
                throw new InvalidOperationException(
                    "WIP limit cannot be lower than the current number of tasks.");
            }

            column.WipLimit = dto.WipLimit.Value;
        }

        await unitOfWork.SaveChangesAsync();

        var taskCount = await columnRepository.CountTasksAsync(columnId);

        return Map(column, taskCount);
    }

    public async Task DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid boardId,
        Guid columnId)
    {
        await EnsureBoardCanBeModifiedAsync(
            organizationId, projectId, boardId);

        var column = await columnRepository.GetByIdAndBoardAsync(
            boardId, columnId)
            ?? throw new KeyNotFoundException("Board column not found.");

        if (await columnRepository.HasTasksAsync(columnId))
        {
            throw new InvalidOperationException(
                "Move or remove the tasks from this column before deleting it.");
        }

        await columnRepository.RemoveAsync(column);
        await unitOfWork.SaveChangesAsync();
    }

    private async Task EnsureStatusExistsAsync(
        Guid projectId,
        Guid statusId)
    {
        var status = await statusRepository.GetByIdAndProjectAsync(
            projectId, statusId);

        if (status is null)
        {
            throw new InvalidOperationException(
                "The selected task status does not belong to this project.");
        }
    }

    private async Task EnsureBoardExistsAsync(
        Guid organizationId,
        Guid projectId,
        Guid boardId)
    {
        var project = await projectRepository.GetByIdAndOrganizationAsync(
            organizationId, projectId);

        if (project is null)
        {
            throw new KeyNotFoundException("Project not found.");
        }

        var board = await boardRepository.GetByIdAndProjectAsync(
            projectId, boardId);

        if (board is null)
        {
            throw new KeyNotFoundException("Board not found.");
        }
    }

    private async Task EnsureBoardCanBeModifiedAsync(
        Guid organizationId,
        Guid projectId,
        Guid boardId)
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
                "Board columns cannot be modified in a completed or archived project.");
        }

        var board = await boardRepository.GetByIdAndProjectAsync(
            projectId, boardId);

        if (board is null)
        {
            throw new KeyNotFoundException("Board not found.");
        }
    }

    private static BoardColumnResponseDto Map(
        BoardColumn column,
        int taskCount)
    {
        return new BoardColumnResponseDto
        {
            Id = column.Id,
            BoardId = column.BoardId,
            StatusId = column.StatusId,
            Name = column.Name,
            SortOrder = column.SortOrder,
            WipLimit = column.WipLimit,
            TaskCount = taskCount
        };
    }
}
