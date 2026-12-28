using Application.DTOs.Notification.Requests;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface INotificationRepository
    {
        Task<Notification?> GetUnreadByGroupKeyAsync(long userId, string groupKey, CancellationToken ct);
        Task AddAsync(Notification notification, CancellationToken ct);
        Task<List<(Notification Notification, bool IsRead)>> GetUserNotificationsAsync(long userId, GetMyNotificationRequest request, CancellationToken ct); 
        Task<int> GetUnreadCountAsync(long userId, CancellationToken ct);
        Task<Notification?> GetByIdAsync(long id, CancellationToken ct);
        Task<NotificationRead?> GetGlobalReadAsync(long userId, long notificationId, CancellationToken ct);
        Task AddGlobalReadAsync(NotificationRead read, CancellationToken ct);
        Task Remove(Notification notification, CancellationToken ct);
    }
}
