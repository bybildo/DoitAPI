using Domain.Enums;

namespace Domain.Entities
{
    public class UserLessonSettings
    {
        public long UserId { get; private set; }
        public User User { get; private set; }

        public long LessonId { get; private set; }
        public Lesson Lesson { get; private set; }

        public LearningMemorizationType MemorizationType { get; set; }

        private UserLessonSettings() { }

        public UserLessonSettings(long userId, long lessonId, LearningMemorizationType memorizationType = LearningMemorizationType.Standard)
        {
            UserId = userId;
            LessonId = lessonId;
            MemorizationType = memorizationType;
        }
    }
}
