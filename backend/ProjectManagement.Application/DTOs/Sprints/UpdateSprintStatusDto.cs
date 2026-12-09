
using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.Sprints;

public class UpdateSprintStatusDto
{
    [Required]
    [RegularExpression("^(Planned|Active|Completed|Cancelled)$")]
    public string Status { get; set; } = "Planned";
}
