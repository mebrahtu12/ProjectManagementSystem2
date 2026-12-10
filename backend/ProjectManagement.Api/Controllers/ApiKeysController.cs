using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.DTOs.ApiKeys;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/organizations/{id:guid}/api-keys")]
public class ApiKeysController(
    IApiKeyService apiKeyService)
    : ControllerBase
{
    private Guid GetCurrentUserId()
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userId, out var parsedUserId))
        {
            throw new UnauthorizedAccessException(
                "Invalid user identity.");
        }

        return parsedUserId;
    }

    [HttpPost]
    [Authorize(Policy = PermissionCodes.MembersManage)]
    public async Task<IActionResult> Create(
        Guid id,
        [FromBody] CreateApiKeyDto dto)
    {
        var result = await apiKeyService.CreateAsync(
            id,
            GetCurrentUserId(),
            dto);

        return Ok(result);
    }

    [HttpGet]
    [Authorize(Policy = PermissionCodes.MembersRead)]
    public async Task<IActionResult> GetAll(Guid id)
    {
        var result = await apiKeyService.GetAllAsync(id);

        return Ok(result);
    }

    [HttpGet("{apiKeyId:guid}")]
    [Authorize(Policy = PermissionCodes.MembersRead)]
    public async Task<IActionResult> GetById(
        Guid id,
        Guid apiKeyId)
    {
        var result = await apiKeyService.GetByIdAsync(
            id,
            apiKeyId);

        return Ok(result);
    }

    [HttpDelete("{apiKeyId:guid}")]
    [Authorize(Policy = PermissionCodes.MembersManage)]
    public async Task<IActionResult> Delete(
        Guid id,
        Guid apiKeyId)
    {
        await apiKeyService.DeleteAsync(id, apiKeyId);

        return NoContent();
    }
}
