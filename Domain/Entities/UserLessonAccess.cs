namespace Domain.Entities
{
    public class UserLessonAccess
    {
        public long UserId { get; set; }
        public  User User { get; set; }
        public long LessonId { get; set; }
        public  Lesson Lesson { get; set; }

        public DateTime AddedAt { get; set; } = DateTime.UtcNow;

        private UserLessonAccess() { }

        public UserLessonAccess(long userId, long lessonId)
        {
            UserId = userId;
            LessonId = lessonId;
        }

        public UserLessonAccess(long userId, Lesson lesson)
        {
            UserId = userId;
            Lesson = lesson;
        }
    }
}
