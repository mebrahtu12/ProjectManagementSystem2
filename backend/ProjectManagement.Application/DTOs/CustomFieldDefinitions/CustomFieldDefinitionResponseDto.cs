namespace ProjectManagement.Application.DTOs.CustomFieldDefinitions;

public class CustomFieldDefinitionResponseDto
{
    public Guid Id { get; set; }

    public Guid ProjectId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string FieldType { get; set; } = string.Empty;

    public string Options { get; set; } = "[]";

    public bool IsRequired { get; set; }
}
