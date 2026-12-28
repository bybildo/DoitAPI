using Application.DTOs.Notification.Requests;
using Application.DTOs.Notification.Responses;
using Application.Interfaces.External;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Notifications.Payloads;
using Domain.Entities;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Application.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly IUnitOfWork _unitOfWork;

        public NotificationService(INotificationRepository notificationRepository, IUnitOfWork unitOfWork)
        {
            _notificationRepository = notificationRepository;
            _unitOfWork = unitOfWork;
        }

        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        public async Task SendAsync<TPayload>(long? userId, TPayload payload, string? groupKey = null, CancellationToken ct = default) where TPayload : INotificationPayload
        {
            if (userId.HasValue && !string.IsNullOrWhiteSpace(groupKey))
            {
                var existing = await _notificationRepository.GetUnreadByGroupKeyAsync(userId.Value, groupKey, ct);
                if (existing is not null)
                {
                    var oldNode = JsonNode.Parse(existing.PayloadJson)?.AsObject();
                    var newNode = JsonSerializer.SerializeToNode(payload, _jsonOptions)?.AsObject();

                    if (oldNode is not null && newNode is not null)
                    {
                        var prevOthers = oldNode["othersCount"]?.GetValue<int>() ?? 0;
                        newNode["othersCount"] = prevOthers + 1;

                        existing.PayloadJson = newNode.ToJsonString(_jsonOptions);
                        existing.CreatedAt = DateTime.UtcNow;

                        await _unitOfWork.SaveChangesAsync(ct);
                        return;
                    }
                }
            }

            var notification = new Notification
            {
                UserId = userId,
                Type = payload.Type,
                GroupKey = groupKey,
                PayloadJson = JsonSerializer.Serialize(payload, _jsonOptions)
            };

            await _notificationRepository.AddAsync(notification, ct);
            await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task MarkAsReadAsync(long userId, long notificationId, CancellationToken ct)
        {
            var notification = await _notificationRepository.GetByIdAsync(notificationId, ct);
            if (notification is null) return;

            if (notification.UserId == userId)
            {
                if (!notification.IsRead)
                {
                    notification.IsRead = true;
                    await _unitOfWork.SaveChangesAsync(ct);
                }
            }
            else if (notification.UserId is null)
            {
                var read = await _notificationRepository.GetGlobalReadAsync(userId, notificationId, ct);
                if (read is null)
                {
                    await _notificationRepository.AddGlobalReadAsync(new NotificationRead
                    {
                        UserId = userId,
                        NotificationId = notificationId,
                        IsRead = true,
                        IsDeleted = false
                    }, ct);
                    await _unitOfWork.SaveChangesAsync(ct);
                }
                else if (!read.IsRead)
                {
                    read.IsRead = true;
                    await _unitOfWork.SaveChangesAsync(ct);
                }
            }
        }

        public async Task DeleteAsync(long userId, long notificationId, CancellationToken ct)
        {
            var notification = await _notificationRepository.GetByIdAsync(notificationId, ct);
            if (notification is null) return;

            if (notification.UserId == userId)
            {
                await _notificationRepository.Remove(notification, ct);
                await _unitOfWork.SaveChangesAsync(ct);
            }
            else if (notification.UserId is null)
            {
                var read = await _notificationRepository.GetGlobalReadAsync(userId, notificationId, ct);
                if (read is null)
                {
                    await _notificationRepository.AddGlobalReadAsync(new NotificationRead
                    {
                        UserId = userId,
                        NotificationId = notificationId,
                        IsRead = true,
                        IsDeleted = true
                    }, ct);
                }
                else
                {
                    read.IsRead = true;
                    read.IsDeleted = true;
                }
                await _unitOfWork.SaveChangesAsync(ct);
            }
        }

        public async Task<List<NotificationResponse>> GetUserNotificationsAsync(long userId, GetMyNotificationRequest request, CancellationToken ct)
        {
            var items = await _notificationRepository.GetUserNotificationsAsync(userId, request, ct);

            return items.Select(x =>
            {
                using var doc = JsonDocument.Parse(x.Notification.PayloadJson);
                return new NotificationResponse()
                {
                    Id = x.Notification.Id,
                    Type = x.Notification.Type,
                    Payload = doc.RootElement.Clone(),
                    IsRead = x.IsRead,
                    CreatedAt = x.Notification.CreatedAt
                };
            }).ToList();
        }

        public async Task<int> GetUnreadCountAsync(long userId, CancellationToken ct)
        {
            return await _notificationRepository.GetUnreadCountAsync(userId, ct);
        }
    }
}
