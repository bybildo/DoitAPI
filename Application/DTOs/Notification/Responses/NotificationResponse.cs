using Domain.Enums;
using System.Text.Json;

namespace Application.DTOs.Notification.Responses
{
    public record NotificationResponse
    {
        public long Id { get; init; }
        public NotificationType Type { get; init; }
        public JsonElement Payload { get; init; }
        public bool IsRead { get; init; }
        public DateTime CreatedAt { get; init; }
    }
}
