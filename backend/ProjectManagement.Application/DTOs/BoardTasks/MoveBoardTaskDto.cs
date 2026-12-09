using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.BoardTasks;

public class MoveBoardTaskDto
{
    [Required]
    public Guid ColumnId { get; set; }

    public string? Rank { get; set; }
}
