using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.DTOs.SsoConnections;
using ProjectManagement.Application.Interfaces.Services;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Route("api/organizations/{organizationId:guid}/sso-connections")]
[Authorize]
public class SsoConnectionsController : ControllerBase
{
    private readonly ISsoConnectionService _service;

    public SsoConnectionsController(ISsoConnectionService service)
    {
        _service = service;
    }

    [HttpPost]
    [Authorize(Policy = PermissionCodes.MembersManage)]
    public async Task<IActionResult> Create(
        Guid organizationId,
        [FromBody] CreateSsoConnectionDto dto)
    {
        var result = await _service.CreateAsync(organizationId, dto);

        return CreatedAtAction(
            nameof(GetById),
            new
            {
                organizationId,
                connectionId = result.Id
            },
            result);
    }

    [HttpGet]
    [Authorize(Policy = PermissionCodes.MembersRead)]
    public async Task<IActionResult> GetAll(Guid organizationId)
    {
        var result = await _service.GetAllAsync(organizationId);

        return Ok(result);
    }

    [HttpGet("{connectionId:guid}")]
    [Authorize(Policy = PermissionCodes.MembersRead)]
    public async Task<IActionResult> GetById(
        Guid organizationId,
        Guid connectionId)
    {
        var result = await _service.GetByIdAsync(
            organizationId,
            connectionId);

        return Ok(result);
    }

    [HttpPut("{connectionId:guid}")]
    [Authorize(Policy = PermissionCodes.MembersManage)]
    public async Task<IActionResult> Update(
        Guid organizationId,
        Guid connectionId,
        [FromBody] UpdateSsoConnectionDto dto)
    {
        var result = await _service.UpdateAsync(
            organizationId,
            connectionId,
            dto);

        return Ok(result);
    }

    [HttpPatch("{connectionId:guid}/status")]
    [Authorize(Policy = PermissionCodes.MembersManage)]
    public async Task<IActionResult> UpdateStatus(
        Guid organizationId,
        Guid connectionId,
        [FromQuery] bool isActive)
    {
        var result = await _service.UpdateStatusAsync(
            organizationId,
            connectionId,
            isActive);

        return Ok(result);
    }
}
