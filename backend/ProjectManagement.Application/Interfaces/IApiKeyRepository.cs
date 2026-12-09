using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface IApiKeyRepository
{
    Task AddAsync(ApiKey apiKey);

    Task<IReadOnlyList<ApiKey>> GetByOrganizationIdAsync(
        Guid organizationId);

    Task<ApiKey?> GetByIdAndOrganizationAsync(
        Guid organizationId,
        Guid apiKeyId);

    Task<bool> ExistsByNameAsync(
        Guid organizationId,
        string name);

    Task RemoveAsync(ApiKey apiKey);
}
