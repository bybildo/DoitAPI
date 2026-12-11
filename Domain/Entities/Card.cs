using Domain.Enums;
using Domain.Exceptions;

namespace Domain.Entities
{
    public class Card
    {
        public long Id { get; init; }
        public long LessonId { get; init; }
        public Lesson Lesson { get; set; }

        public int Index { get; set; }

        public long? TermId { get; set; }
        public Collocation? Term { get; init; }
        public string? TermImageUrl { get; set; }

        public long? DefinitionId { get; set; }
        public Collocation? Definition { get; init; }
        public string? DefinitionImageUrl { get; set; }

        public string? CustomTermAudioUrl { get; set; }
        public string? CustomDefinitionAudioUrl { get; set; }

        public ICollection<CardStatistics> Statistics { get; init; }
        public Card() { }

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

        public void UpdateCustomAudio(CardSideType side, string? audioUrl)
        {
            if (side == CardSideType.Term)
                CustomTermAudioUrl = audioUrl;
            else
                CustomDefinitionAudioUrl = audioUrl;
        }
    }
}
