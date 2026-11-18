
using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.Projects;

public class CreateProjectDto
{
    [Required]
    [StringLength(150, MinimumLength = 3)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(20, MinimumLength = 2)]
    [RegularExpression(@"^[A-Za-z0-9_-]+$",
        ErrorMessage = "Project key can only contain letters, numbers, underscores, and hyphens.")]
    public string Key { get; set; } = string.Empty;

    [Required]
    public DateOnly StartDate { get; set; }

    [Required]
    public DateOnly DueDate { get; set; }

    [Required]
    public DateOnly EndDate { get; set; }
}

