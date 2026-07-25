namespace Domain.Entities
{
    public class Card
    {
        public long Id { get; private set; }
        public long LessonId { get; private set; }
        public Lesson Lesson { get; set; }

        public long TermId { get; private set; }
        public Collocation Term { get; private set; }

        public long DefinitionId { get; private set; }
        public Collocation Definition { get; private set; }

        private Card() { }

        public Card(long termId, long definitionId)
        {
            TermId = termId;
            DefinitionId = definitionId;
        }
    }
}
