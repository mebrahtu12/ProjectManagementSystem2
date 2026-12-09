using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces.Repositories;


public interface IAuditLogRepository
{
    Task AddAsync(AuditLog auditLog);

    Task<IReadOnlyList<AuditLog>> GetByOrganizationIdAsync(
        Guid organizationId,
        int limit);

    Task<AuditLog?> GetByIdAndOrganizationAsync(
        Guid organizationId,
        Guid auditLogId);
}
