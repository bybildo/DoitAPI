using Domain.Enums;
using System.Text.Json.Serialization;

namespace Application.Notifications.Payloads
{
    public interface INotificationPayload
    {
        NotificationType Type { get; }
    }
}
