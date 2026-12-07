
using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.ProjectDeliverables;

public class UpdateProjectDeliverableDto
{
    [Required]
    [StringLength(150, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public DateOnly DueDate { get; set; }

    [Required]
    public string Status { get; set; } = string.Empty;
}
