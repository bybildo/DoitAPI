namespace Domain.Entities
{
    public class LessonTag
    {
        public long LessonId { get; private set; }
        public Lesson Lesson { get; set; }

        public long TagId { get; private set; }
        public Tag Tag { get; private set; }

        private LessonTag() { }

        public LessonTag(long lessonId, long tagId)
        {
            LessonId = lessonId;
            TagId = tagId;
        }

        public LessonTag(Tag tag)
        {
            Tag = tag;
        }
    }
}
