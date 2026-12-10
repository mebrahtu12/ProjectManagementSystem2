using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.DTOs.ResourcePermissions;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/organizations/{id:guid}/resource-permissions")]
public class ResourcePermissionsController(
    IResourcePermissionService permissionService)
    : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = PermissionCodes.MembersManage)]
    public async Task<IActionResult> Create(
        Guid id,
        [FromBody] CreateResourcePermissionDto dto)
    {
        var result = await permissionService.CreateAsync(id, dto);

        return Ok(result);
    }

    [HttpGet]
    [Authorize(Policy = PermissionCodes.MembersRead)]
    public async Task<IActionResult> GetAll(Guid id)
    {
        var result = await permissionService.GetAllAsync(id);

        return Ok(result);
    }

    [HttpGet("{permissionId:guid}")]
    [Authorize(Policy = PermissionCodes.MembersRead)]
    public async Task<IActionResult> GetById(
        Guid id,
        Guid permissionId)
    {
        var result = await permissionService.GetByIdAsync(
            id,
            permissionId);

        return Ok(result);
    }

    [HttpPut("{permissionId:guid}")]
    [Authorize(Policy = PermissionCodes.MembersManage)]
    public async Task<IActionResult> Update(
        Guid id,
        Guid permissionId,
        [FromBody] UpdateResourcePermissionDto dto)
    {
        var result = await permissionService.UpdateAsync(
            id,
            permissionId,
            dto);

        return Ok(result);
    }

    [HttpDelete("{permissionId:guid}")]
    [Authorize(Policy = PermissionCodes.MembersManage)]
    public async Task<IActionResult> Delete(
        Guid id,
        Guid permissionId)
    {
        await permissionService.DeleteAsync(id, permissionId);

        return NoContent();
    }
}
