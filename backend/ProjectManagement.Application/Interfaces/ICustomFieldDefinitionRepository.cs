using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface ICustomFieldDefinitionRepository
{
    Task AddAsync(CustomFieldDefinition definition);

    Task<IReadOnlyList<CustomFieldDefinition>> GetByProjectIdAsync(
        Guid projectId);

    Task<CustomFieldDefinition?> GetByIdAndProjectAsync(
        Guid projectId,
        Guid definitionId);

    Task<bool> ExistsByNameAsync(
        Guid projectId,
        string name,
        Guid? excludeId = null);

    Task<bool> HasValuesAsync(Guid definitionId);

    Task RemoveAsync(CustomFieldDefinition definition);
}
