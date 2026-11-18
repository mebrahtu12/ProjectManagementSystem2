
using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.TaskDependencies;

public class CreateTaskDependencyDto
{
    [Required]
    public Guid PredecessorTaskId { get; set; }

    [Required]
    public Guid SuccessorTaskId { get; set; }

    [Required]
    [RegularExpression("^(FinishToStart|StartToStart|FinishToFinish|StartToFinish)$")]
    public string Type { get; set; } = "FinishToStart";

    [Range(0, 525600)]
    public int LagMinutes { get; set; }
}

