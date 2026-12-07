using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.BoardTasks;

public class AddBoardTaskDto
{
    [Required]
    public Guid TaskId { get; set; }

    [Required]
    public Guid ColumnId { get; set; }

    public string? Rank { get; set; }
}
