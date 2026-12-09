using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.BoardColumns;

public class CreateBoardColumnDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public Guid StatusId { get; set; }

    [Range(0, 10000)]
    public int SortOrder { get; set; }

    // 0 means unlimited.
    [Range(0, 10000)]
    public int WipLimit { get; set; }
}
