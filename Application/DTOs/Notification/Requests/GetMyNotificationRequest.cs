using Application.DTOs.Internal;

namespace Application.DTOs.Notification.Requests
{
    public record GetMyNotificationRequest : PaginationRequest
    {
        public bool UnreadOnly { get; init; } = false;
    }
}
