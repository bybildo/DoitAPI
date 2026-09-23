namespace Domain.Entities
{
    public class CollectionLesson
    {
        public long CollectionId { get; set; }
        public Collection Collection { get; set; }

        public long LessonId { get; set; }
        public Lesson Lesson { get; set; }

        public DateTime AddedAt { get; set; } = DateTime.UtcNow;

        private CollectionLesson() { }

        public CollectionLesson(long collectionId, long lessonId)
        {
            CollectionId = collectionId;
            LessonId = lessonId;
        }

        public CollectionLesson(Collection collection, long lessonId)
        {
            Collection = collection;
            LessonId = lessonId;
        }
    }
}
