namespace Domain.Entities
{
    public class LessonTag
    {
        public Guid LessonId { get; private set; }
        public Lesson Lesson { get;  private set; }

        public long TagId { get; private set; }
        public Tag Tag { get; private set; }

        private LessonTag() { }

        public LessonTag(Guid lessonId, long tagId)
        {
            LessonId = lessonId;
            TagId = tagId;
        }

        public LessonTag(Guid lessonId, Tag tag)
        {
            LessonId = lessonId;
            Tag = tag;
        }
    }
}
