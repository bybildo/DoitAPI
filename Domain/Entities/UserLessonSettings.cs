using Domain.Enums;

namespace Domain.Entities
{
    public class UserLessonSettings
    {
        public Guid UserId { get; private set; }
        public User User { get; private set; }

        public Guid LessonId { get; private set; }
        public Lesson Lesson { get; private set; }

        public LearningMemorizationType MemorizationType { get; set; }

        private UserLessonSettings() { }

        public UserLessonSettings(Guid userId, Guid lessonId, LearningMemorizationType memorizationType = LearningMemorizationType.Standard)
        {
            UserId = userId;
            LessonId = lessonId;
            MemorizationType = memorizationType;
        }
    }
}
