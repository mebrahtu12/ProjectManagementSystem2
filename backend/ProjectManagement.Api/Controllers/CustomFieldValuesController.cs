using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.DTOs.CustomFieldValues;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route(
    "api/organizations/{id:guid}/projects/{projectId:guid}/tasks/{taskId:guid}/custom-fields")]
public class CustomFieldValuesController(
    ICustomFieldValueService valueService) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetAll(
        Guid id,
        Guid projectId,
        Guid taskId)
    {
        var result = await valueService.GetAllAsync(
            id, projectId, taskId);

        return Ok(result);
    }

    [HttpPut]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Set(
        Guid id,
        Guid projectId,
        Guid taskId,
        [FromBody] SetCustomFieldValueDto dto)
    {
        var result = await valueService.SetAsync(
            id, projectId, taskId, dto);

        return Ok(result);
    }

    [HttpDelete("{definitionId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Remove(
        Guid id,
        Guid projectId,
        Guid taskId,
        Guid definitionId)
    {
        await valueService.RemoveAsync(
            id, projectId, taskId, definitionId);

        return NoContent();
    }
}
