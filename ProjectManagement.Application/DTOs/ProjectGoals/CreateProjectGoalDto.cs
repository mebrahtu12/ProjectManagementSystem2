using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.ProjectGoals;

public class CreateProjectGoalDto
{
    [Required]
    [StringLength(150, MinimumLength = 2)]
    public string Title { get; set; } = string.Empty;

    // Leave null when creating a top-level goal.
    public Guid? ParentId { get; set; }

    [Range(typeof(decimal), "0.01", "999999999")]
    public decimal TargetValue { get; set; }

    [Range(typeof(decimal), "0", "999999999")]
    public decimal CurrentValue { get; set; }

    public DateOnly DueDate { get; set; }

    public string Status { get; set; } = "Planned";
}
