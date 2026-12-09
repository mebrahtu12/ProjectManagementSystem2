using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.Teams;

public class CreateTeamDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string Description { get; set; } = string.Empty;
}
