using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.SavedViews;

public class CreateSavedViewDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string ViewType { get; set; } = string.Empty;

    [Required]
    public string FilterJson { get; set; } = "{}";

    public bool IsShared { get; set; }
}
