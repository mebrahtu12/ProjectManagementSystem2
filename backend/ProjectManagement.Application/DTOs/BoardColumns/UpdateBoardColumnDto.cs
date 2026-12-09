using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.BoardColumns;

public class UpdateBoardColumnDto
{
    [StringLength(100, MinimumLength = 2)]
    public string? Name { get; set; }

    public Guid? StatusId { get; set; }

    [Range(0, 10000)]
    public int? SortOrder { get; set; }

    [Range(0, 10000)]
    public int? WipLimit { get; set; }
}
