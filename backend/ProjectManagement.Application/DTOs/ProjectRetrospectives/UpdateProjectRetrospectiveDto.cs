using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.ProjectRetrospectives;

public class UpdateProjectRetrospectiveDto
{
    [StringLength(150, MinimumLength = 2)]
    public string? Title { get; set; }

    public string? Notes { get; set; }

    public DateOnly? HeldAt { get; set; }
}
