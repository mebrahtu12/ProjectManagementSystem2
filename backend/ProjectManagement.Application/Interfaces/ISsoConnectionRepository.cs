using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces.Repositories;

public interface ISsoConnectionRepository
{
    Task AddAsync(SsoConnection connection);

    Task<IReadOnlyList<SsoConnection>> GetByOrganizationIdAsync(
        Guid organizationId);

    Task<SsoConnection?> GetByIdAndOrganizationAsync(
        Guid organizationId,
        Guid connectionId);

    Task<bool> ExistsForDomainAsync(
        Guid organizationId,
        string domain,
        Guid? excludeConnectionId = null);

    void Remove(SsoConnection connection);
}
