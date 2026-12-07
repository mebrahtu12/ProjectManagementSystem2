using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.CustomFieldDefinitions;

public class CreateCustomFieldDefinitionDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string FieldType { get; set; } = string.Empty;

    // For dropdown fields, provide a JSON array such as ["Internal","External"].
    public string Options { get; set; } = "[]";

    public bool IsRequired { get; set; }
}
