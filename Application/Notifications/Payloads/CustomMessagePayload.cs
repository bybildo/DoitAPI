using Domain.Enums;
using System.Text.Json.Serialization;

namespace Application.Notifications.Payloads
{
    public record LocalizedText(string Title, string Body);

    public record CustomMessagePayload : INotificationPayload
    {
        [JsonIgnore]
        public NotificationType Type => NotificationType.CustomMessage;

        public Dictionary<string, LocalizedText> Translations { get; init; } = [];

    }
}
