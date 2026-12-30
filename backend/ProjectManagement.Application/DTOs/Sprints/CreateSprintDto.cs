
using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.Sprints;

public class CreateSprintDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string Goal { get; set; } = string.Empty;

    [Required]
    public DateOnly StartDate { get; set; }

    // Optional: when omitted, Settings workspace default sprint
    // length (DefaultSprintLengthDays) is applied from StartDate.
    public DateOnly? EndDate { get; set; }
}
