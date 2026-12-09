
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface IRolePermissionRepository
{
    Task AddAsync(RolePermission rolePermission);

    Task<IReadOnlyList<RolePermission>> GetByRoleIdAsync(Guid roleId);
}
