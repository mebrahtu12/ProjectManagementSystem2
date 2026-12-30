using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface ISettingsRepository
{
    Task<OrganizationSettings?> GetOrganizationSettingsAsync(Guid organizationId);
    Task AddOrganizationSettingsAsync(OrganizationSettings settings);
    Task ApplyProjectDefaultsAsync(Guid organizationId, Guid projectId);
    Task<object> BuildOrganizationExportAsync(Guid organizationId);
    Task DeleteOrganizationDataAsync(Guid organizationId);
    Task LeaveOrganizationAsync(Guid organizationId, Guid userId);
}
