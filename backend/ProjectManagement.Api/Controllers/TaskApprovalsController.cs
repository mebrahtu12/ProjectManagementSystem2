using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Application.Constants;
using ProjectManagement.Application.DTOs.Tasks;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/organizations/{id:guid}/projects/{projectId:guid}/tasks/{taskId:guid}/approval")]
public class TaskApprovalsController(ITaskApprovalService approvalService) : ControllerBase
{
    [HttpPost("submit")]
    [Authorize(Policy = PermissionCodes.TasksRead)]
    public async Task<IActionResult> Submit(Guid id, Guid projectId, Guid taskId, [FromBody] TaskApprovalActionDto dto) =>
        Ok(await approvalService.SubmitAsync(id, projectId, taskId, CurrentUserId(), dto.Comment));

    [HttpPost("approve")]
    [Authorize(Policy = PermissionCodes.TasksRead)]
    public async Task<IActionResult> Approve(Guid id, Guid projectId, Guid taskId, [FromBody] TaskApprovalActionDto dto) =>
        Ok(await approvalService.ApproveAsync(id, projectId, taskId, CurrentUserId(), dto.Comment));

    [HttpPost("send-back")]
    [Authorize(Policy = PermissionCodes.TasksRead)]
    public async Task<IActionResult> SendBack(Guid id, Guid projectId, Guid taskId, [FromBody] TaskApprovalActionDto dto) =>
        Ok(await approvalService.SendBackAsync(id, projectId, taskId, CurrentUserId(), dto.Comment));

    private Guid CurrentUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}

[ApiController]
[Authorize]
[Route("api/organizations/{id:guid}/notifications")]
public class NotificationsController(ITaskApprovalService approvalService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(Guid id) =>
        Ok(await approvalService.GetNotificationsAsync(id, CurrentUserId()));

    [HttpPatch("{notificationId:guid}/read")]
    public async Task<IActionResult> MarkRead(Guid id, Guid notificationId)
    {
        await approvalService.MarkNotificationReadAsync(id, CurrentUserId(), notificationId);
        return NoContent();
    }

    private Guid CurrentUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
