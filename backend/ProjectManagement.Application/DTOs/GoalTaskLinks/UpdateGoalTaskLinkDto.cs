using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.GoalTaskLinks;

public class UpdateGoalTaskLinkDto
{
    [Range(typeof(decimal), "0.01", "1000000")]
    public decimal Weight { get; set; }
}
