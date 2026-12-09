using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.ProjectBaselines;

public class CreateProjectBaselineDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;
}
