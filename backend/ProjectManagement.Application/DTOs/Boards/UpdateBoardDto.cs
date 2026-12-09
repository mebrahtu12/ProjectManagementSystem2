using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.Boards;

public class UpdateBoardDto
{
    [StringLength(100, MinimumLength = 2)]
    public string? Name { get; set; }

    [StringLength(50)]
    public string? BoardType { get; set; }
}
