 namespace Domain.Entities
{
    public class UserLessonActivity
    {
        public long UserId { get; set; }
        public User? User { get; set; }
        public long LessonId { get; set; }
        public Lesson? Lesson { get; set; }
        public DateOnly Date { get; set; }
        public int SessionCount { get; set; }
        public double EnergySpent { get; set; } 
        public int NewCardsCount { get; set; }
        public int ReviewedCardsCount { get; set; }

        private UserLessonActivity() { }

        public UserLessonActivity(long userId, long lessonId, DateOnly date)
        {
            UserId = userId;
            LessonId = lessonId;
            Date = date;
        }
    }
}
