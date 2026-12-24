using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Application.Interfaces;

public interface INotificationRepository
{
    Task AddAsync(Notification notification);
    Task<IReadOnlyList<Notification>> GetByUserAsync(Guid organizationId, Guid userId);
    Task<Notification?> GetByIdAsync(Guid organizationId, Guid userId, Guid notificationId);
}
