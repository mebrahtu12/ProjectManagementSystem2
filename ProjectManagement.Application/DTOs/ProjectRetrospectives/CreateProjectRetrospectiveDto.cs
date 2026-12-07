using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.ProjectRetrospectives;

public class CreateProjectRetrospectiveDto
{
    [Required]
    [StringLength(150, MinimumLength = 2)]
    public string Title { get; set; } = string.Empty;

    public string Notes { get; set; } = string.Empty;

    [Required]
    public DateOnly HeldAt { get; set; }

    [Required]
    public Guid SprintId { get; set; }
}
