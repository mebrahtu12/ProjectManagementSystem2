using ProjectManagement.Application.Constants;
using ProjectManagement.Application.DTOs.Tasks;
using ProjectManagement.Application.Interfaces;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Services;

// Member submits -> TeamLead approves -> ProjectManager approves
// -> Admin/Owner confirms -> Confirmed. Any reviewer can send back.
public class TaskApprovalService(
    ITaskRepository taskRepository,
    IProjectMemberRepository projectMemberRepository,
    IOrganizationMemberRepository organizationMemberRepository,
    ITaskAssigneeRepository taskAssigneeRepository,
    IOrganizationAuthorizationService authorizationService,
    INotificationRepository notificationRepository,
    IUserRepository userRepository,
    IUnitOfWork unitOfWork) : ITaskApprovalService
{
    public async Task<TaskResponseDto> SubmitAsync(
        Guid organizationId, Guid projectId, Guid taskId, Guid userId, string comment)
    {
        var task = await GetTaskAsync(projectId, taskId);
        if (task.ApprovalStage == "Confirmed")
            throw new InvalidOperationException("This task is already confirmed.");
        if (task.ApprovalStage is "TeamLeadReview" or "ProjectManagerReview" or "AdminOwnerReview")
            throw new InvalidOperationException("This task is already waiting for approval.");

        var assignees = await taskAssigneeRepository.GetByTaskIdAsync(taskId);
        var submitterMember = await projectMemberRepository.GetByProjectAndUserAsync(projectId, userId);
        var isAssignee = submitterMember is not null &&
            assignees.Any(a => a.ProjectMemberId == submitterMember.Id);
        var projectRole = await GetProjectRoleAsync(projectId, userId);
        var isOwnerAdmin = await IsOwnerAdminAsync(organizationId, userId);
        if (!isAssignee && !isOwnerAdmin)
            throw new InvalidOperationException("Only the assigned person can submit this task for approval.");

        task.SubmittedById = userId;
        task.SubmittedAt = DateTimeOffset.UtcNow;
        task.TeamLeadApprovedById = null;
        task.ProjectManagerApprovedById = null;
        task.ConfirmedById = null;
        task.ConfirmedAt = null;
        if (string.IsNullOrWhiteSpace(comment))
            throw new InvalidOperationException("Write what you did before submitting for approval.");
        task.ApprovalComment = comment.Trim();

        // Start after the submitter's own level.
        task.ApprovalStage =
            isOwnerAdmin ? "AdminOwnerReview" :
            projectRole == ProjectRoleNames.ProjectManager ? "AdminOwnerReview" :
            projectRole == ProjectRoleNames.TeamLead ? "ProjectManagerReview" :
            "TeamLeadReview";

        await NotifyNextReviewersAsync(organizationId, projectId, task,
            "Task waiting for approval",
            $"'{task.Title}' was submitted. What they did: {task.ApprovalComment}");
        await unitOfWork.SaveChangesAsync();
        return Map(task);
    }

    public async Task<TaskResponseDto> ApproveAsync(
        Guid organizationId, Guid projectId, Guid taskId, Guid userId, string comment)
    {
        var task = await GetTaskAsync(projectId, taskId);
        await EnsureReviewerAsync(organizationId, projectId, task, userId);
        if (!string.IsNullOrWhiteSpace(comment))
            task.ApprovalComment = comment.Trim(); 

        switch (task.ApprovalStage)
        {
            case "TeamLeadReview":
                task.TeamLeadApprovedById = userId;
                task.ApprovalStage = "ProjectManagerReview";
                await NotifyNextReviewersAsync(organizationId, projectId, task,
                    "Task waiting for approval",
                    $"Team Lead approved '{task.Title}'. It is waiting for Project Manager approval.");
                break;
            case "ProjectManagerReview":
                task.ProjectManagerApprovedById = userId;
                task.ApprovalStage = "AdminOwnerReview";
                await NotifyNextReviewersAsync(organizationId, projectId, task,
                    "Task waiting for confirmation",
                    $"Project Manager approved '{task.Title}'. It is waiting for Admin/Owner confirmation.");
                break;
            case "AdminOwnerReview":
                task.ConfirmedById = userId;
                task.ConfirmedAt = DateTimeOffset.UtcNow;
                task.ApprovalStage = "Confirmed";
                if (task.SubmittedById.HasValue)
                    await NotifyAsync(organizationId, projectId, task, task.SubmittedById.Value,
                        "Task confirmed", $"'{task.Title}' is confirmed.");
                break;
            default:
                throw new InvalidOperationException("This task is not waiting for approval.");
        }

        await unitOfWork.SaveChangesAsync();
        return Map(task);
    }

    public async Task<TaskResponseDto> SendBackAsync(
        Guid organizationId, Guid projectId, Guid taskId, Guid userId, string comment)
    {
        var task = await GetTaskAsync(projectId, taskId);
        await EnsureReviewerAsync(organizationId, projectId, task, userId);
        if (string.IsNullOrWhiteSpace(comment))
            throw new InvalidOperationException("Write a comment so the member knows what to fix.");
        task.ApprovalStage = "SentBack";
        task.ApprovalComment = comment.Trim();
        if (task.SubmittedById.HasValue)
            await NotifyAsync(organizationId, projectId, task, task.SubmittedById.Value,
                "Task sent back", $"'{task.Title}' was sent back: {task.ApprovalComment}");
        await unitOfWork.SaveChangesAsync();
        return Map(task);
    }

    public async Task<IReadOnlyList<NotificationDto>> GetNotificationsAsync(
        Guid organizationId, Guid userId)
    {
        var notifications = await notificationRepository.GetByUserAsync(organizationId, userId);
        return notifications.Select(n => new NotificationDto
        {
            Id = n.Id, ProjectId = n.ProjectId, TaskId = n.TaskId,
            Title = n.Title, Message = n.Message,
            IsRead = n.IsRead, CreatedAt = n.CreatedAt
        }).ToList();
    }

    public async Task MarkNotificationReadAsync(
        Guid organizationId, Guid userId, Guid notificationId)
    {
        var notification = await notificationRepository.GetByIdAsync(organizationId, userId, notificationId);
        if (notification is null) throw new KeyNotFoundException("Notification not found.");
        notification.IsRead = true;
        await unitOfWork.SaveChangesAsync();
    }

    private async Task EnsureReviewerAsync(
        Guid organizationId, Guid projectId, Tasks task, Guid userId)
    {
        if (task.SubmittedById == userId && task.ApprovalStage != "AdminOwnerReview")
            throw new InvalidOperationException("You cannot approve your own submitted task.");
        var projectRole = await GetProjectRoleAsync(projectId, userId);
        var isOwnerAdmin = await IsOwnerAdminAsync(organizationId, userId);
        var allowed = task.ApprovalStage switch
        {
            "TeamLeadReview" => projectRole == ProjectRoleNames.TeamLead ||
                                 projectRole == ProjectRoleNames.ProjectManager || isOwnerAdmin,
            "ProjectManagerReview" => projectRole == ProjectRoleNames.ProjectManager || isOwnerAdmin,
            "AdminOwnerReview" => isOwnerAdmin,
            _ => false
        };
        if (!allowed)
            throw new InvalidOperationException("This approval step is not for your role.");
    }

    private async Task NotifyNextReviewersAsync(
        Guid organizationId, Guid projectId, Tasks task, string title, string message)
    {
        var recipients = new HashSet<Guid>();
        if (task.ApprovalStage is "TeamLeadReview" or "ProjectManagerReview")
        {
            var wantedRole = task.ApprovalStage == "TeamLeadReview"
                ? ProjectRoleNames.TeamLead : ProjectRoleNames.ProjectManager;
            var members = await projectMemberRepository.GetByProjectIdAsync(projectId);
            foreach (var member in members.Where(m =>
                string.Equals(m.Role, wantedRole, StringComparison.OrdinalIgnoreCase)))
                recipients.Add(member.UserId);
        }
        if (task.ApprovalStage == "AdminOwnerReview" || recipients.Count == 0)
        {
            var orgMembers = await organizationMemberRepository.GetByOrganizationIdAsync(organizationId);
            foreach (var member in orgMembers)
            {
                if (await IsOwnerAdminAsync(organizationId, member.UserId))
                    recipients.Add(member.UserId);
            }
        }
        foreach (var recipient in recipients.Where(id => id != task.SubmittedById))
            await NotifyAsync(organizationId, projectId, task, recipient, title, message);
    }

    private async Task NotifyAsync(
        Guid organizationId, Guid projectId, Tasks task, Guid userId, string title, string message)
    {
        var recipient = await userRepository.GetByIdAsync(userId);
        if (recipient is not null)
        {
            var enabled = title.Contains("confirmed", StringComparison.OrdinalIgnoreCase)
                ? recipient.NotifyConfirmed
                : title.Contains("sent back", StringComparison.OrdinalIgnoreCase)
                    ? recipient.NotifySentBack
                    : recipient.NotifyApprovalRequests;
            if (!enabled) return;
        }
        await notificationRepository.AddAsync(new Notification
        {
            OrganizationId = organizationId,
            UserId = userId,
            ProjectId = projectId,
            TaskId = task.Id,
            Title = title,
            Message = message,
            CreatedAt = DateTimeOffset.UtcNow
        });
    }

    private async Task<Tasks> GetTaskAsync(Guid projectId, Guid taskId) =>
        await taskRepository.GetByIdAndProjectAsync(projectId, taskId)
        ?? throw new KeyNotFoundException("Task not found.");

    private async Task<string?> GetProjectRoleAsync(Guid projectId, Guid userId)
    {
        var member = await projectMemberRepository.GetByProjectAndUserAsync(projectId, userId);
        return member is null ? null : ProjectRoleNames.Normalize(member.Role);
    }

    private Task<bool> IsOwnerAdminAsync(Guid organizationId, Guid userId) =>
        authorizationService.HasOrganizationRoleAsync(organizationId, userId, "Owner", "Admin");

    private static TaskResponseDto Map(Tasks task) => new()
    {
        Id = task.Id, ProjectId = task.ProjectId, PhaseId = task.PhaseId,
        MilestoneId = task.MilestoneId, ParentTaskId = task.ParentTaskId,
        StatusId = task.StatusId, PriorityId = task.PriorityId,
        ReporterId = task.ReporterId, Title = task.Title,
        Description = task.Description, StartDate = task.StartDate,
        DueDate = task.DueDate, Estimate = task.Estimate, SortKey = task.SortKey,
        IsParentTask = task.ParentTaskId == task.Id,
        ApprovalStage = task.ApprovalStage,
        SubmittedById = task.SubmittedById,
        ApprovalComment = task.ApprovalComment
    };
}
