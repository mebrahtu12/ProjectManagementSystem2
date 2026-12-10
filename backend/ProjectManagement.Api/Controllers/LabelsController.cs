
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.DTOs.Labels;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Route("api/organizations/{id:guid}/projects/{projectId:guid}/labels")]
[Authorize]
public class LabelsController(ILabelService labelService) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Create(
        Guid id,
        Guid projectId,
        [FromBody] CreateLabelDto dto)
    {
        var result = await labelService.CreateAsync(id, projectId, dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id, projectId, labelId = result.Id },
            result);
    }

    [HttpGet]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetAll(
        Guid id,
        Guid projectId)
    {
        var result = await labelService.GetAllAsync(id, projectId);
        return Ok(result);
    }

    [HttpGet("{labelId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetById(
        Guid id,
        Guid projectId,
        Guid labelId)
    {
        var result = await labelService.GetByIdAsync(
            id, projectId, labelId);

        return Ok(result);
    }

    [HttpPut("{labelId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Update(
        Guid id,
        Guid projectId,
        Guid labelId,
        [FromBody] UpdateLabelDto dto)
    {
        var result = await labelService.UpdateAsync(
            id, projectId, labelId, dto);

        return Ok(result);
    }

    [HttpDelete("{labelId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Delete(
        Guid id,
        Guid projectId,
        Guid labelId)
    {
        await labelService.DeleteAsync(id, projectId, labelId);
        return NoContent();
    }
}
