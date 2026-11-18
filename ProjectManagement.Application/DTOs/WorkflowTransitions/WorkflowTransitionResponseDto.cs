
namespace ProjectManagement.Application.DTOs.WorkflowTransitions;

public class WorkflowTransitionResponseDto
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public Guid FromStatusId { get; set; }
    public Guid ToStatusId { get; set; }
    public string Conditions { get; set; } = string.Empty;
}

