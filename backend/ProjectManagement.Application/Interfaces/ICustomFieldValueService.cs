using ProjectManagement.Application.DTOs.CustomFieldValues;

namespace ProjectManagement.Application.Interfaces;

public interface ICustomFieldValueService
{
    Task<CustomFieldValueResponseDto> SetAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId,
        SetCustomFieldValueDto dto);

    Task<IReadOnlyList<CustomFieldValueResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId);

    Task RemoveAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId,
        Guid definitionId);
}
