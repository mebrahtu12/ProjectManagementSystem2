using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;

using ProjectManagement.Application.Interfaces.Services;
namespace ProjectManagement.Api.Controllers;

[ApiController]
[Route("api/organizations/{organizationId:guid}/audit-logs")]
[Authorize]
public class AuditLogsController : ControllerBase
{
    private readonly IAuditLogService _service;

    public AuditLogsController(IAuditLogService service)
    {
        _service = service;
    }

    [HttpGet]
    [Authorize(Policy = PermissionCodes.MembersRead)]
    public async Task<IActionResult> GetAll(
        Guid organizationId,
        [FromQuery] Guid? actorId,
        [FromQuery] string? action,
        [FromQuery] string? targetType,
        [FromQuery] int limit = 100)
    {
        var result = await _service.GetAllAsync(
            organizationId,
            actorId,
            action,
            targetType,
            limit);

        return Ok(result);
    }

    [HttpGet("{auditLogId:guid}")]
    [Authorize(Policy = PermissionCodes.MembersRead)]
    public async Task<IActionResult> GetById(
        Guid organizationId,
        Guid auditLogId)
    {
        var result = await _service.GetByIdAsync(
            organizationId,
            auditLogId);

        return Ok(result);
    }
}
