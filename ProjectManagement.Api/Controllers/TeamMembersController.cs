
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.DTOs.TeamMembers;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Route("api/organizations/{id:guid}/teams/{teamId:guid}/members")]
[Authorize]
public class TeamMembersController(
    ITeamMemberService teamMemberService) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PermissionCodes.TeamsRead)]
    public async Task<IActionResult> GetMembers(
        Guid id,
        Guid teamId)
    {
        try
        {
            var members = await teamMemberService.GetMembersAsync(
                id, teamId);

            return Ok(members);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost]
    [Authorize(Policy = PermissionCodes.TeamsManage)]
    public async Task<IActionResult> AddMember(
        Guid id,
        Guid teamId,
        [FromBody] CreateTeamMemberDto dto)
    {
        try
        {
            var member = await teamMemberService.AddMemberAsync(
                id, teamId, dto);

            return CreatedAtAction(
                nameof(GetMembers),
                new { id, teamId },
                member);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{memberId:guid}")]
    [Authorize(Policy = PermissionCodes.TeamsManage)]
    public async Task<IActionResult> UpdateMember(
        Guid id,
        Guid teamId,
        Guid memberId,
        [FromBody] UpdateTeamMemberDto dto)
    {
        try
        {
            var member = await teamMemberService.UpdateMemberAsync(
                id, teamId, memberId, dto);

            return Ok(member);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{memberId:guid}")]
    [Authorize(Policy = PermissionCodes.TeamsManage)]
    public async Task<IActionResult> RemoveMember(
        Guid id,
        Guid teamId,
        Guid memberId)
    {
        try
        {
            await teamMemberService.RemoveMemberAsync(
                id, teamId, memberId);

            return Ok(new
            {
                message = "Team member deactivated successfully."
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPatch("{memberId:guid}/reactivate")]
    [Authorize(Policy = PermissionCodes.TeamsManage)]
    public async Task<IActionResult> ReactivateMember(
        Guid id,
        Guid teamId,
        Guid memberId)
    {
        try
        {
            var member = await teamMemberService.ReactivateMemberAsync(
                id, teamId, memberId);

            return Ok(member);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

