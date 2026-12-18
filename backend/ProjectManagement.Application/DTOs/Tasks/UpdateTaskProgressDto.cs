
using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.Tasks;

public class UpdateTaskProgressDto
{
    [Required]
    public Guid StatusId { get; set; }
}
