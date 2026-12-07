namespace ProjectManagement.Application.DTOs.CustomFieldValues;

public class CustomFieldValueResponseDto
{
    public Guid Id { get; set; }

    public Guid TaskId { get; set; }

    public Guid FieldDefinitionId { get; set; }

    public string Value { get; set; } = string.Empty;
}
