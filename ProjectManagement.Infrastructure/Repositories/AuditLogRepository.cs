using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces.Repositories;
using ProjectManagement.Infrastructure.Data;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Infrastructure.Repositories;


public class AuditLogRepository : IAuditLogRepository
{
    private readonly AppDbContext _context;

    public AuditLogRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(AuditLog auditLog)
    {
        await _context.AuditLogs.AddAsync(auditLog);
    }

    public async Task<IReadOnlyList<AuditLog>>
        GetByOrganizationIdAsync(Guid organizationId, int limit)
    {
        return await _context.AuditLogs
            .AsNoTracking()
            .Where(x => x.OrganizationId == organizationId)
            .OrderByDescending(x => x.CreatedAt)
            .Take(limit)
            .ToListAsync();
    }

    public async Task<AuditLog?> GetByIdAndOrganizationAsync(
        Guid organizationId,
        Guid auditLogId)
    {
        return await _context.AuditLogs
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.OrganizationId == organizationId &&
                x.Id == auditLogId);
    }
}
