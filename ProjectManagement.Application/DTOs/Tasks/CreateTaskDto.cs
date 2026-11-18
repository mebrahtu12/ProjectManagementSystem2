
using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.Tasks;

public class CreateTaskDto
{
    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string Title { get; set; } = string.Empty;

    [StringLength(5000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public Guid PhaseId { get; set; }

    [Required]
    public Guid MilestoneId { get; set; }

    // Leave null when creating a top-level task.
    public Guid? ParentTaskId { get; set; }

    [Required]
    public Guid StatusId { get; set; }

    [Required]
    public Guid PriorityId { get; set; }

    [Required]
    public DateOnly StartDate { get; set; }

    [Required]
    public DateOnly DueDate { get; set; }

    [Range(0, 1000000)]
    public decimal Estimate { get; set; }

    [StringLength(100)]
    public string SortKey { get; set; } = string.Empty;
}

