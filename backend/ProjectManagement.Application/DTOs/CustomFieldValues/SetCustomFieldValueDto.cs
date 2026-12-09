using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Application.DTOs.CustomFieldValues;

public class SetCustomFieldValueDto
{
    [Required]
    public Guid FieldDefinitionId { get; set; }

    // Supply a valid JSON value, for example: "ABC Company", 5000, true.
    [Required]
    public string Value { get; set; } = string.Empty;
}
