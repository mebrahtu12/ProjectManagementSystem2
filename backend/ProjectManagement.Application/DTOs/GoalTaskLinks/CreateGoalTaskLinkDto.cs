using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.GoalTaskLinks;

public class CreateGoalTaskLinkDto
{
    [Required]
    public Guid GoalId { get; set; }

    [Required]
    public Guid TaskId { get; set; }

    [Range(typeof(decimal), "0.01", "1000000")]
    public decimal Weight { get; set; } = 1;
}
