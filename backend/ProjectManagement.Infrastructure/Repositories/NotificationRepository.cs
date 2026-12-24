using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Infrastructure.Data;
using ProjectManagementSystem.Domain.Entities;

namespace ProjectManagement.Infrastructure.Repositories;

public class NotificationRepository(AppDbContext context) : INotificationRepository
{
    public async Task AddAsync(Notification notification) =>
        await context.Notifications.AddAsync(notification);

    public async Task<IReadOnlyList<Notification>> GetByUserAsync(Guid organizationId, Guid userId) =>
        await context.Notifications.AsNoTracking()
            .Where(n => n.OrganizationId == organizationId && n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Take(50)
            .ToListAsync();

    public async Task<Notification?> GetByIdAsync(Guid organizationId, Guid userId, Guid notificationId) =>
        await context.Notifications.FirstOrDefaultAsync(n =>
            n.Id == notificationId && n.OrganizationId == organizationId && n.UserId == userId);
}
