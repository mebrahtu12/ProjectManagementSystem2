
using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.WorkflowTransitions;

public class CreateWorkflowTransitionDto
{
    [Required]
    public Guid FromStatusId { get; set; }

    [Required]
    public Guid ToStatusId { get; set; }

    [StringLength(2000)]
    public string Conditions { get; set; } = string.Empty;
}

