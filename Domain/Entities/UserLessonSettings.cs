using Domain.Enums;

namespace Domain.Entities
{
    public class UserLessonSettings
    {
        public long UserId { get; private set; }
        public User User { get; private set; }

        public long LessonId { get; private set; }
        public Lesson Lesson { get; private set; }

        public bool IsFavorite { get; set; } = false;
        public DateOnly? Deadline { get; set; } = null;
        public DateTime? OpenedAt { get; set; } = null;
        public DateTime? LastStudiedAt { get; set; } = null;
        public DateTime? LastFsrsStudiedAt { get; set; } = null; // Чи и рахуєм

        public bool IsEnergyIgnored { get; set; } = false;
        public double? DailyEnergy { get; set; } = null;

        public sbyte Progress { get; set; } = 0;

        public bool IsNewSession(DateTime now, TimeSpan sessionTimeout) => LastStudiedAt == null || (now - LastStudiedAt.Value) >= sessionTimeout;

        private UserLessonSettings() { }

        public UserLessonSettings(long userId, long lessonId)
        {
            UserId = userId;
            LessonId = lessonId;
        }

        public UserLessonSettings(long userId, long lessonId, DateTime openedAt)
        {
            UserId = userId;
            LessonId = lessonId;
            OpenedAt = openedAt;
        }
    }
}
