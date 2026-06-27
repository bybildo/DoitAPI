namespace Domain.Entities
{
    public class Card
    {
        public long Id { get; private set; }
        public Guid LessonId { get; private set; }

        public long TermId { get; private set; }
        public Collocation Term { get; private set; }

        public long DefinitionId { get; private set; }
        public Collocation Definition { get; private set; }

        private Card() { }

        public Card(Guid lessonId, long termId, long definitionId)
        {
            LessonId = lessonId;
            TermId = termId;
            DefinitionId = definitionId;
        }
    }
}
