using Microsoft.AspNetCore.Authorization;

namespace ProjectManagement.Api.Authorization;

public class PermissionRequirement(string permissionCode)
    : IAuthorizationRequirement
{
    public string PermissionCode { get; } = permissionCode;
}
