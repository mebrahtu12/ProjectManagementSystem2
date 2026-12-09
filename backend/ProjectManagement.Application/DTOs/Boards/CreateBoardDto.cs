using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.Boards;

public class CreateBoardDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string BoardType { get; set; } = "Kanban";
}
