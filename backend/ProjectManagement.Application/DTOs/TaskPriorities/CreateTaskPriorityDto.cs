using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.TaskPriorities;

public class CreateTaskPriorityDto
{
    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [StringLength(30)]
    public string Color { get; set; } = string.Empty;
}
