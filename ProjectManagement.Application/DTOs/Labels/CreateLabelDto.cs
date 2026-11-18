
using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.Labels;

public class CreateLabelDto
{
    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [StringLength(30)]
    public string Color { get; set; } = "#808080";
}

