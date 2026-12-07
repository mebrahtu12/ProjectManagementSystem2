
namespace ProjectManagement.Application.Interfaces;

public interface IRoleService
{
    Task InitializeOrganizationRolesAsync(
        Guid organizationId,
        Guid organizationMemberId);
}
