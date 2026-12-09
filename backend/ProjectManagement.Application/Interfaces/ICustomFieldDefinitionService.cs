using ProjectManagement.Application.DTOs.CustomFieldDefinitions;

namespace ProjectManagement.Application.Interfaces;

public interface ICustomFieldDefinitionService
{
    Task<CustomFieldDefinitionResponseDto> CreateAsync(
        Guid organizationId,
        Guid projectId,
        CreateCustomFieldDefinitionDto dto);

    Task<IReadOnlyList<CustomFieldDefinitionResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId);

    Task<CustomFieldDefinitionResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid definitionId);

    Task<CustomFieldDefinitionResponseDto> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid definitionId,
        UpdateCustomFieldDefinitionDto dto);

    Task DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid definitionId);
}
