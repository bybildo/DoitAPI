using Domain.Exceptions;

namespace Domain.Entities
{
    public class Card
    {
        public long Id { get; private set; }
        public long LessonId { get; private set; }
        public Lesson Lesson { get; set; }

        public int Index { get; set; }

        public long? TermId { get; private set; }
        public Collocation? Term { get; init; }
        public string? TermImageUrl { get; private set; }

        public long? DefinitionId { get; private set; }
        public Collocation? Definition { get; init; }
        public string? DefinitionImageUrl { get; private set; }

        public ICollection<CardStatistics> Statistics { get; init; }
        private Card() { }

        public Card(long? termId, long? definitionId, string? termPictureUrl = null, string? definitionPictureUrl = null)
        {
            if ((termId == null && termPictureUrl == null)
                || (definitionId == null && definitionPictureUrl == null))
                throw new EntityCreationException("Card must have term and definition");

            TermId = termId;
            DefinitionId = definitionId;
            TermImageUrl = termPictureUrl;
            DefinitionImageUrl = definitionPictureUrl;
        }

        public void UpdateDetails(long? termId, long? definitionId, string? termImageUrl, string? definitionImageUrl)
        {
            if ((termId == null && termImageUrl == null)
               || (definitionId == null && definitionImageUrl == null))
                throw new EntityCreationException("Card must have term and definition");

            TermId = termId;
            DefinitionId = definitionId;
            TermImageUrl = termImageUrl;
            DefinitionImageUrl = definitionImageUrl;
        }
    }
}
