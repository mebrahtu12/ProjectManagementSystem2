using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface ICustomFieldValueRepository
{
    Task AddAsync(CustomFieldValue value);

    Task<IReadOnlyList<CustomFieldValue>> GetByTaskIdAsync(
        Guid taskId);

    Task<CustomFieldValue?> GetByTaskAndDefinitionAsync(
        Guid taskId,
        Guid definitionId);

    Task RemoveAsync(CustomFieldValue value);
}
