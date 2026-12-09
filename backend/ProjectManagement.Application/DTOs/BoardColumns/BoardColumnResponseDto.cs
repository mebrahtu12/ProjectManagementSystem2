namespace ProjectManagement.Application.DTOs.BoardColumns;

public class BoardColumnResponseDto
{
    public Guid Id { get; set; }

    public Guid BoardId { get; set; }

    public Guid StatusId { get; set; }

    public string Name { get; set; } = string.Empty;

    public int SortOrder { get; set; }

    public int WipLimit { get; set; }

    public int TaskCount { get; set; }
}
