namespace Domain.Entities
{
    public class Card
    {
        public Guid Id { get; private set; }
        public Guid LessonId { get; private set; }

        public Guid TermId { get; private set; }
        public Collocation Term { get; private set; }

        public Guid DefinitionId { get; private set; }
        public Collocation Definition { get; private set; }

        private Card() { }

        public Card(Guid lessonId, Guid termId, Guid definitionId)
        {
            Id = Guid.NewGuid();
            LessonId = lessonId;
            TermId = termId;
            DefinitionId = definitionId;
        }
    }
}
