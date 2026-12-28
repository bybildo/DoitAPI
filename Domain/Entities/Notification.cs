using Domain.Enums;

namespace Domain.Entities
{
    public class Notification
    {
        public long Id { get; set; }

        public long? UserId { get; set; }
        public User User { get; set; }

        public NotificationType Type { get; set; }
        public string? GroupKey { get; set; }
        public string PayloadJson { get; set; } = "{}";
        // Актуально лише коли UserId != null
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<NotificationRead> GlobalReads { get; private set; } = [];
    }
}
