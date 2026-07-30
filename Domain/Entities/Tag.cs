namespace Domain.Entities
{
    public class Tag
    {
        public long Id { get; private set; }
        public string Text { get; private set; }
        public int UsesTotal { get; private set; }


        public ICollection<LessonTag> LessonTags { get; set; } = [];

        private Tag() { }
        public Tag(string text)
        {
            Text = text;
            UsesTotal = 0;
        }

        public void AddUses()
        {
            UsesTotal++;
        }
    }
}
