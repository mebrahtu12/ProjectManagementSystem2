using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.TaskAssignees;

public class CreateTaskAssigneeDto
{
    [Required]
    public Guid ProjectMemberId { get; set; }
}
