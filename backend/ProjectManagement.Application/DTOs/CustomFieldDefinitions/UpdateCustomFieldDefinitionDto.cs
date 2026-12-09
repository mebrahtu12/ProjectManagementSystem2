using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.CustomFieldDefinitions;

public class UpdateCustomFieldDefinitionDto
{
    [StringLength(100, MinimumLength = 2)]
    public string? Name { get; set; }

    public string? FieldType { get; set; }

    public string? Options { get; set; }

    public bool? IsRequired { get; set; }
}
