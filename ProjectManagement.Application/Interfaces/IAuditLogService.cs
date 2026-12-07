using ProjectManagement.Application.DTOs.AuditLogs;

namespace ProjectManagement.Application.Interfaces.Services;

public interface IAuditLogService
{
    Task CreateAsync(
        Guid organizationId,
        CreateAuditLogDto dto);

    Task<IReadOnlyList<AuditLogResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid? actorId = null,
        string? action = null,
        string? targetType = null,
        int limit = 100);

    Task<AuditLogResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid auditLogId);
}
