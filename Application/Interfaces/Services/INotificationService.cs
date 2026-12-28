using Application.DTOs.Notification.Requests;
using Application.DTOs.Notification.Responses;
using Application.Notifications.Payloads;

namespace Application.Interfaces.Services
{
    public interface INotificationService
    {
        Task SendAsync<TPayload>(long? userId, TPayload payload, string? groupKey = null, CancellationToken ct = default) where TPayload : INotificationPayload;
        Task<List<NotificationResponse>> GetUserNotificationsAsync(long userId, GetMyNotificationRequest request, CancellationToken ct);
        Task<int> GetUnreadCountAsync(long userId, CancellationToken ct);
        Task MarkAsReadAsync(long userId, long notificationId, CancellationToken ct);
        Task DeleteAsync(long userId, long notificationId, CancellationToken ct);
    }
}
