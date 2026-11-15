
using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.Organizations;

public class UpdateOrganizationDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(50, MinimumLength = 2)]
    [RegularExpression(@"^[a-z0-9-]+$",
        ErrorMessage = "Slug can contain lowercase letters, numbers, and hyphens only.")]
    public string Slug { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    public string Plan { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    public string Status { get; set; } = string.Empty;
}


