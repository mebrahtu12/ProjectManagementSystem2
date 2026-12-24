using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.DTOs.ProjectMembers;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Route("api/organizations/{id:guid}/projects/{projectId:guid}/members")]
[Authorize]
public class ProjectMembersController(
    IProjectMemberService projectMemberService) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetMembers(
        Guid id,
        Guid projectId)
    {
        var result =
            await projectMemberService.GetMembersAsync(id, projectId);

        return Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> AddMember(
        Guid id,
        Guid projectId,
        [FromBody] AddProjectMemberDto dto)
    {
        if (!TryGetRequesterId(out var requesterId))
            return Unauthorized("Invalid authenticated user.");

        var result =
            await projectMemberService.AddMemberAsync(
                id, projectId, requesterId, dto);

        return Ok(result);
    }

    [HttpPut("{memberId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> UpdateMember(
        Guid id,
        Guid projectId,
        Guid memberId,
        [FromBody] UpdateProjectMemberDto dto)
    {
        if (!TryGetRequesterId(out var requesterId))
            return Unauthorized("Invalid authenticated user.");

        var result =
            await projectMemberService.UpdateMemberAsync(
                id,
                projectId,
                memberId,
                requesterId,
                dto);

        return Ok(result);
    }

    [HttpDelete("{memberId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> RemoveMember(
        Guid id,
        Guid projectId,
        Guid memberId)
    {
        if (!TryGetRequesterId(out var requesterId))
            return Unauthorized("Invalid authenticated user.");

        await projectMemberService.RemoveMemberAsync(
            id,
            projectId,
            memberId,
            requesterId);

        return NoContent();
    }

    private bool TryGetRequesterId(out Guid requesterId)
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        return Guid.TryParse(userIdValue, out requesterId);
    }
}