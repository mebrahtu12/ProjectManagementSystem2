
namespace ProjectManagement.Application.DTOs.TaskLabels;

public class TaskLabelResponseDto
{
    public Guid Id { get; set; }
    public Guid TaskId { get; set; }
    public Guid LabelId { get; set; }
    public string LabelName { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
}

