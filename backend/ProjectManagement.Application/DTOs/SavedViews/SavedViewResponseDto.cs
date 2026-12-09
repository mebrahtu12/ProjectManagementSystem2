namespace ProjectManagement.Application.DTOs.SavedViews;

public class SavedViewResponseDto
{
    public Guid Id { get; set; }

    public Guid ProjectId { get; set; }

    public Guid OwnerId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string ViewType { get; set; } = string.Empty;

    public string FilterJson { get; set; } = "{}";

    public bool IsShared { get; set; }
}
