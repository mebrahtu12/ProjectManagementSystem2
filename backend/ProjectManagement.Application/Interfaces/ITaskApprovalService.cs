using ProjectManagement.Application.DTOs.Tasks;

namespace ProjectManagement.Application.Interfaces;

public interface ITaskApprovalService
{
    Task<TaskResponseDto> SubmitAsync(Guid organizationId, Guid projectId, Guid taskId, Guid userId, string comment); 
    Task<TaskResponseDto> ApproveAsync(Guid organizationId, Guid projectId, Guid taskId, Guid userId, string comment);
    Task<TaskResponseDto> SendBackAsync(Guid organizationId, Guid projectId, Guid taskId, Guid userId, string comment);
    Task<IReadOnlyList<NotificationDto>> GetNotificationsAsync(Guid organizationId, Guid userId);
    Task MarkNotificationReadAsync(Guid organizationId, Guid userId, Guid notificationId);
}
