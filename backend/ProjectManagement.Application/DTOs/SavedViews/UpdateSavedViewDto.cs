using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.SavedViews;

public class UpdateSavedViewDto
{
    [StringLength(100, MinimumLength = 2)]
    public string? Name { get; set; }

    [StringLength(50)]
    public string? ViewType { get; set; }

    public string? FilterJson { get; set; }

    public bool? IsShared { get; set; }
}
