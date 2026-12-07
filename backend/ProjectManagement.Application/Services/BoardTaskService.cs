using ProjectManagement.Application.DTOs.BoardTasks;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class BoardTaskService(
    IBoardTaskRepository boardTaskRepository,
    IBoardColumnRepository columnRepository,
    IBoardRepository boardRepository,
    ITaskRepository taskRepository,
    IProjectRepository projectRepository,
    IUnitOfWork unitOfWork) : IBoardTaskService
{
    public async Task<BoardTaskResponseDto> AddAsync(
        Guid organizationId,
        Guid projectId,
        Guid boardId,
        AddBoardTaskDto dto)
    {
        await EnsureBoardCanBeModifiedAsync(
            organizationId, projectId, boardId);

        var task = await taskRepository.GetByIdAndProjectAsync(
            projectId, dto.TaskId)
            ?? throw new KeyNotFoundException("Task not found.");

        var column = await columnRepository.GetByIdAndBoardAsync(
            boardId, dto.ColumnId)
            ?? throw new KeyNotFoundException(
                "The selected column does not belong to this board.");

        if (await boardTaskRepository.ExistsAsync(boardId, task.Id))
        {
            throw new InvalidOperationException(
                "This task is already assigned to this board.");
        }

        await EnsureWipLimitAllowsTaskAsync(column);

        var boardTask = new BoardTask
        {
            Id = Guid.NewGuid(),
            BoardId = boardId,
            ColumnId = column.Id,
            TaskId = task.Id,
            Rank = NormalizeRank(dto.Rank)
        };

        // Moving a task to a column also changes its task status.
        task.StatusId = column.StatusId;

        await boardTaskRepository.AddAsync(boardTask);
        await unitOfWork.SaveChangesAsync();

        return Map(boardTask);
    }

    public async Task<IReadOnlyList<BoardTaskResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId,
        Guid boardId)
    {
        await EnsureBoardExistsAsync(
            organizationId, projectId, boardId);

        var boardTasks = await boardTaskRepository.GetByBoardIdAsync(
            boardId);

        return boardTasks.Select(Map).ToList();
    }

    public async Task<BoardTaskResponseDto> MoveAsync(
        Guid organizationId,
        Guid projectId,
        Guid boardId,
        Guid taskId,
        MoveBoardTaskDto dto)
    {
        await EnsureBoardCanBeModifiedAsync(
            organizationId, projectId, boardId);

        var boardTask = await boardTaskRepository.GetByBoardAndTaskAsync(
            boardId, taskId)
            ?? throw new KeyNotFoundException(
                "The task is not assigned to this board.");

        var task = await taskRepository.GetByIdAndProjectAsync(
            projectId, taskId)
            ?? throw new KeyNotFoundException("Task not found.");

        var destinationColumn = await columnRepository.GetByIdAndBoardAsync(
            boardId, dto.ColumnId)
            ?? throw new KeyNotFoundException(
                "The destination column does not belong to this board.");

        var isChangingColumn =
            boardTask.ColumnId != destinationColumn.Id;

        if (isChangingColumn)
        {
            await EnsureWipLimitAllowsTaskAsync(destinationColumn);

            boardTask.ColumnId = destinationColumn.Id;
            task.StatusId = destinationColumn.StatusId;
        }

        boardTask.Rank = NormalizeRank(dto.Rank);

        await unitOfWork.SaveChangesAsync();

        return Map(boardTask);
    }

    public async Task RemoveAsync(
        Guid organizationId,
        Guid projectId,
        Guid boardId,
        Guid taskId)
    {
        await EnsureBoardCanBeModifiedAsync(
            organizationId, projectId, boardId);

        var boardTask = await boardTaskRepository.GetByBoardAndTaskAsync(
            boardId, taskId)
            ?? throw new KeyNotFoundException(
                "The task is not assigned to this board.");

        // Removing a task from a board does not delete the actual task.
        await boardTaskRepository.RemoveAsync(boardTask);

        await unitOfWork.SaveChangesAsync();
    }

    private async Task EnsureWipLimitAllowsTaskAsync(
        BoardColumn column)
    {
        if (column.WipLimit == 0)
        {
            return;
        }

        var currentCount = await columnRepository.CountTasksAsync(
            column.Id);

        if (currentCount >= column.WipLimit)
        {
            throw new InvalidOperationException(
                $"The column '{column.Name}' has reached its WIP limit.");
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
                "Board tasks cannot be modified in a completed or archived project.");
        }

        var board = await boardRepository.GetByIdAndProjectAsync(
            projectId, boardId);

        if (board is null)
        {
            throw new KeyNotFoundException("Board not found.");
        }
    }

    private static string NormalizeRank(string? rank)
    {
        if (!string.IsNullOrWhiteSpace(rank))
        {
            if (rank.Length > 100)
            {
                throw new ArgumentException(
                    "Rank cannot exceed 100 characters.");
            }

            return rank.Trim();
        }

        // Fixed-width numeric text so alphabetical ordering is chronological.
        return DateTimeOffset.UtcNow
            .Ticks
            .ToString("D19");
    }

    private static BoardTaskResponseDto Map(BoardTask boardTask)
    {
        return new BoardTaskResponseDto
        {
            Id = boardTask.Id,
            BoardId = boardTask.BoardId,
            ColumnId = boardTask.ColumnId,
            TaskId = boardTask.TaskId,
            Rank = boardTask.Rank
        };
    }
}
