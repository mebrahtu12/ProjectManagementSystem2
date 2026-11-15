
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface IPermissionRepository
{
    Task<IReadOnlyList<Permission>> GetAllAsync();

    Task<Permission?> GetByCodeAsync(string code);

    Task AddAsync(Permission permission);
    Task<Permission?> GetByIdAsync(Guid id);
}

