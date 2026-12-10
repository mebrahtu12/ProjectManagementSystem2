using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.DTOs.CustomFieldDefinitions;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route(
    "api/organizations/{id:guid}/projects/{projectId:guid}/custom-fields")]
public class CustomFieldDefinitionsController(
    ICustomFieldDefinitionService definitionService) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetAll(
        Guid id,
        Guid projectId)
    {
        var result = await definitionService.GetAllAsync(id, projectId);

        return Ok(result);
    }

    [HttpGet("{definitionId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetById(
        Guid id,
        Guid projectId,
        Guid definitionId)
    {
        var result = await definitionService.GetByIdAsync(
            id, projectId, definitionId);

        return Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Create(
        Guid id,
        Guid projectId,
        [FromBody] CreateCustomFieldDefinitionDto dto)
    {
        var result = await definitionService.CreateAsync(
            id, projectId, dto);

        return CreatedAtAction(
            nameof(GetById),
            new
            {
                id,
                projectId,
                definitionId = result.Id
            },
            result);
    }

    [HttpPut("{definitionId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Update(
        Guid id,
        Guid projectId,
        Guid definitionId,
        [FromBody] UpdateCustomFieldDefinitionDto dto)
    {
        var result = await definitionService.UpdateAsync(
            id, projectId, definitionId, dto);

        return Ok(result);
    }

    [HttpDelete("{definitionId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Delete(
        Guid id,
        Guid projectId,
        Guid definitionId)
    {
        await definitionService.DeleteAsync(
            id, projectId, definitionId);

        return NoContent();
    }
}
