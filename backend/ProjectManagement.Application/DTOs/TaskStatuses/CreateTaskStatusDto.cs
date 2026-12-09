using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.TaskStatuses;

public class CreateTaskStatusDto
{
    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [RegularExpression("^(ToDo|InProgress|Done|Cancelled)$")]
    public string Category { get; set; } = "ToDo";

    [Range(0, 1000)]
    public int SortOrder { get; set; }
}
