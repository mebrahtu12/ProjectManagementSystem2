using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.TaskWatchers;

public class CreateTaskWatcherDto
{
    [Required]
    public Guid UserId { get; set; }
}
