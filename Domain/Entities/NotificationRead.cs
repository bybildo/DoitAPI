namespace Domain.Entities
{
    public class NotificationRead
    {
        public long NotificationId { get; set; }
        public Notification Notification { get; set; }

        public long UserId { get; set; }
        public User User { get; set; }

        public bool IsRead { get; set; }
        public bool IsDeleted { get; set; }
    }
}
