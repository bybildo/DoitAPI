using Domain.Enums;

namespace Domain.Entities
{
    public class UserLessonSettings
    {
        public long UserId { get; private set; }
        public User User { get; private set; }

        public long LessonId { get; private set; }
        public Lesson Lesson { get; private set; }

        public LearningMemorizationType MemorizationType { get; set; } = LearningMemorizationType.Standard;
        public bool IsFavorite { get; set; } = false;
        public DateTime? OpenedAt { get; set; } = null;

        public double CurrentQuota { get; set; } = 0;
        public double? DailyQuota { get; set; } = null;

        public sbyte Progress { get; set; } = 0;

        private UserLessonSettings() { }

        public UserLessonSettings(long userId, long lessonId)
        {
            UserId = userId;
            LessonId = lessonId;
        }

        public UserLessonSettings(long userId, long lessonId, LearningMemorizationType memorizationType)
        {
            UserId = userId;
            LessonId = lessonId;
            MemorizationType = memorizationType;
        }

        public UserLessonSettings(long userId, long lessonId, DateTime openedAt)
        {
            UserId = userId;
            LessonId = lessonId;
            OpenedAt = openedAt;
        }
    }
}
