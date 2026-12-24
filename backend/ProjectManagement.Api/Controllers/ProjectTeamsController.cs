using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.DTOs.ProjectTeams;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/organizations/{id:guid}/projects/{projectId:guid}/teams")]
public class ProjectTeamsController(IProjectTeamService teamService) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PermissionCodes.ProjectsRead)]
    public async Task<IActionResult> GetAll(Guid id, Guid projectId) =>
        Ok(await teamService.GetAllAsync(id, projectId));

    [HttpPost]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Create(Guid id, Guid projectId, [FromBody] CreateProjectTeamDto dto) =>
        Ok(await teamService.CreateAsync(id, projectId, dto));

    [HttpPut("{teamId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Update(Guid id, Guid projectId, Guid teamId, [FromBody] CreateProjectTeamDto dto) =>
        Ok(await teamService.UpdateAsync(id, projectId, teamId, dto));

    [HttpDelete("{teamId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> Delete(Guid id, Guid projectId, Guid teamId)
    {
        await teamService.DeleteAsync(id, projectId, teamId);
        return NoContent();
    }

    [HttpPost("{teamId:guid}/members")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> AddMember(Guid id, Guid projectId, Guid teamId, [FromBody] AddProjectTeamMemberDto dto) =>
        Ok(await teamService.AddMemberAsync(id, projectId, teamId, dto));

    [HttpDelete("{teamId:guid}/members/{memberId:guid}")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> RemoveMember(Guid id, Guid projectId, Guid teamId, Guid memberId) =>
        Ok(await teamService.RemoveMemberAsync(id, projectId, teamId, memberId));

    [HttpPut("{teamId:guid}/permissions")]
    [Authorize(Policy = PermissionCodes.ProjectsManage)]
    public async Task<IActionResult> SetPermission(Guid id, Guid projectId, Guid teamId, [FromBody] SetProjectTeamPermissionDto dto) =>
        Ok(await teamService.SetPermissionAsync(id, projectId, teamId, dto));
}
