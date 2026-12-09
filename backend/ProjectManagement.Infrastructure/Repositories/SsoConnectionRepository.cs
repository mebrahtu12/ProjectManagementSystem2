using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces.Repositories;
using ProjectManagement.Infrastructure.Data;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Infrastructure.Repositories;
public class SsoConnectionRepository : Application.Interfaces.Repositories.ISsoConnectionRepository
{
    private readonly AppDbContext _context;


    public SsoConnectionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(SsoConnection connection)
    {
        await _context.SsoConnections.AddAsync(connection);
    }

    public async Task<IReadOnlyList<SsoConnection>>
        GetByOrganizationIdAsync(Guid organizationId)
    {
        return await _context.SsoConnections
            .AsNoTracking()
            .Where(x => x.OrganizationId == organizationId)
            .OrderByDescending(x => x.Id)
            .ToListAsync();
    }

    public async Task<SsoConnection?> GetByIdAndOrganizationAsync(
        Guid organizationId,
        Guid connectionId)
    {
        return await _context.SsoConnections
            .FirstOrDefaultAsync(x =>
                x.OrganizationId == organizationId &&
                x.Id == connectionId);
    }

    public async Task<bool> ExistsForDomainAsync(
        Guid organizationId,
        string domain,
        Guid? excludeConnectionId = null)
    {
        var query = _context.SsoConnections.Where(x =>
            x.OrganizationId == organizationId &&
            x.Domain.ToLower() == domain.ToLower());

        if (excludeConnectionId.HasValue)
        {
            query = query.Where(x =>
                x.Id != excludeConnectionId.Value);
        }

        return await query.AnyAsync();
    }

    public void Remove(SsoConnection connection)
    {
        _context.SsoConnections.Remove(connection);
    }
}
