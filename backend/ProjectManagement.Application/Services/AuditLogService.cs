using System.Text.Json;
using ProjectManagement.Application.DTOs.AuditLogs;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Application.Interfaces.Repositories;
using ProjectManagement.Application.Interfaces.Services;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

public class AuditLogService : IAuditLogService
{
    private readonly IAuditLogRepository _auditRepository;
    private readonly IOrganizationRepository _organizationRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AuditLogService(
        IAuditLogRepository auditRepository,
        IOrganizationRepository organizationRepository,
        IUnitOfWork unitOfWork)
    {
        _auditRepository = auditRepository;
        _organizationRepository = organizationRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task CreateAsync(
        Guid organizationId,
        CreateAuditLogDto dto)
    {
        if (dto.ActorId == Guid.Empty)
            throw new ArgumentException("Actor ID is required.");

        if (string.IsNullOrWhiteSpace(dto.Action))
            throw new ArgumentException("Action is required.");

        if (string.IsNullOrWhiteSpace(dto.TargetType))
            throw new ArgumentException("Target type is required.");

        if (dto.TargetId == Guid.Empty)
            throw new ArgumentException("Target ID is required.");

        var organization =
            await _organizationRepository.GetByIdAsync(organizationId);

        if (organization is null)
            throw new KeyNotFoundException("Organization not found.");

        var metadata = dto.Metadata is null
            ? "{}"
            : JsonSerializer.Serialize(dto.Metadata);

        var auditLog = new AuditLog
        {
            Id = Guid.NewGuid(),
            OrganizationId = organizationId,
            ActorId = dto.ActorId,
            Action = dto.Action.Trim(),
            TargetType = dto.TargetType.Trim(),
            TargetId = dto.TargetId,
            Metadata = metadata,
            CreatedAt = DateTimeOffset.UtcNow
        };

        await _auditRepository.AddAsync(auditLog);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<AuditLogResponseDto>> GetAllAsync(
        Guid organizationId,
        Guid? actorId = null,
        string? action = null,
        string? targetType = null,
        int limit = 100)
    {
        var organization =
            await _organizationRepository.GetByIdAsync(organizationId);

        if (organization is null)
            throw new KeyNotFoundException("Organization not found.");

        if (limit < 1 || limit > 500)
            throw new ArgumentException(
                "Limit must be between 1 and 500.");

        var logs = await _auditRepository.GetByOrganizationIdAsync(
            organizationId,
            limit);

        var filteredLogs = logs.AsEnumerable();

        if (actorId.HasValue)
        {
            filteredLogs = filteredLogs.Where(x =>
                x.ActorId == actorId.Value);
        }

        if (!string.IsNullOrWhiteSpace(action))
        {
            filteredLogs = filteredLogs.Where(x =>
                x.Action.Equals(
                    action.Trim(),
                    StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(targetType))
        {
            filteredLogs = filteredLogs.Where(x =>
                x.TargetType.Equals(
                    targetType.Trim(),
                    StringComparison.OrdinalIgnoreCase));
        }

        return filteredLogs.Select(Map).ToList();
    }

    public async Task<AuditLogResponseDto> GetByIdAsync(
        Guid organizationId,
        Guid auditLogId)
    {
        var log =
            await _auditRepository.GetByIdAndOrganizationAsync(
                organizationId,
                auditLogId);

        if (log is null)
            throw new KeyNotFoundException("Audit log not found.");

        return Map(log);
    }

    private static AuditLogResponseDto Map(AuditLog log)
    {
        return new AuditLogResponseDto
        {
            Id = log.Id,
            OrganizationId = log.OrganizationId,
            ActorId = log.ActorId,
            Action = log.Action,
            TargetType = log.TargetType,
            TargetId = log.TargetId,
            Metadata = log.Metadata,
            CreatedAt = log.CreatedAt
        };
    }
}
