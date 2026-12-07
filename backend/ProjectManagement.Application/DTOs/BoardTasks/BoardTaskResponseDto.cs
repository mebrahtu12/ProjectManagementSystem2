namespace ProjectManagement.Application.DTOs.BoardTasks;

public class BoardTaskResponseDto
{
    public Guid Id { get; set; }

    public Guid BoardId { get; set; }

    public Guid ColumnId { get; set; }

    public Guid TaskId { get; set; }

    public string Rank { get; set; } = string.Empty;
}
