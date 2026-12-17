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

        public bool IsEnergyIgnored { get; set; } = false;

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
