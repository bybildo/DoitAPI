using Application.DTOs.Notification.Requests;
using Application.DTOs.Notification.Responses;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/notifications")]
    public class NotificationController : BaseController
    {
        private INotificationService _notificationService;

        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<List<NotificationResponse>>> GetMyNotifications([FromQuery] GetMyNotificationRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            var notifications = await _notificationService.GetUserNotificationsAsync(userId, request, ct);
            return Ok(notifications);
        }

        [HttpPatch("{id:long}/read")]
        [Authorize]
        public async Task<IActionResult> MarkAsRead(long id, CancellationToken ct = default)
        {
            var userId = await GetUserIdAsync();
            await _notificationService.MarkAsReadAsync(userId, id, ct);
            return NoContent();
        }

        [HttpDelete("{id:long}")]
        [Authorize]
        public async Task<IActionResult> Delete(long id, CancellationToken ct = default)
        {
            var userId = await GetUserIdAsync();
            await _notificationService.DeleteAsync(userId, id, ct);
            return NoContent();
        }
    }
}
