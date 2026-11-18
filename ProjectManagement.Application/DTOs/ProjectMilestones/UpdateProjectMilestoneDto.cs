
using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.ProjectMilestones;

public class UpdateProjectMilestoneDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public Guid PhaseId { get; set; }

    [Required]
    public DateOnly DueDate { get; set; }

    [Required]
    public string Status { get; set; } = string.Empty;
}
