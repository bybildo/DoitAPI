using Domain.Constants;
using Domain.Exceptions;
using Domain.ValueObjects;

namespace Domain.Entities
{
    public class Lesson
    {
        public Guid Id { get; private set; }
        public Guid UserId { get; private set; }
        public int TopicId { get; private set; }
        public string Title { get; private set; }
        public string Description { get; private set; }
        public LanguageDirection? LanguageDirection { get; private set; }
        public IReadOnlyCollection<Card> Cards { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        public Lesson() { }

        public Lesson(Guid userId, string title, string description, int topicId, List<Card> cards, string? fromLanguage = null, string? toLanguage = null)
        {
            if (userId == Guid.Empty)
                throw new EntityCreationException(DomainErrors.EmptyUserId);

            if (string.IsNullOrWhiteSpace(title) || title.Trim().Length > LessonConstants.MaxTitleLength)
                throw new EntityCreationException(DomainErrors.TitleLengthOutOfRange, LessonConstants.MaxTitleLength);

            if (string.IsNullOrWhiteSpace(description) || description.Trim().Length > LessonConstants.MaxDescriptionLength)
                throw new EntityCreationException(DomainErrors.DescriptionLengthOutOfRange, LessonConstants.MaxDescriptionLength);

            if (topicId != SystemTopicIds.Language && (fromLanguage != null || toLanguage != null))
                throw new EntityCreationException(DomainErrors.LanguagesNotAllowedForTopic);

            if (topicId == SystemTopicIds.Language && (fromLanguage == null || toLanguage == null))
                throw new EntityCreationException(DomainErrors.LanguagesRequiredForLanguageTopic);

            if (cards == null || cards.Count == 0)
                throw new EntityCreationException(DomainErrors.EmptyCards);

            if (cards.Count > LessonConstants.MaxCardsLength)
                throw new EntityCreationException(DomainErrors.MaxCardsCountExceeded, LessonConstants.MaxCardsLength);

            if (topicId == SystemTopicIds.Language)
                this.LanguageDirection = new LanguageDirection(fromLanguage, toLanguage);
            else
                this.LanguageDirection = null;

            this.Id = Guid.NewGuid();
            this.UserId = userId;
            this.Title = title.Trim();
            this.Description = description.Trim();
            this.TopicId = topicId;
            this.Cards = cards;
            this.CreatedAt = DateTime.UtcNow;
            this.UpdatedAt = DateTime.UtcNow;
        }

        public Lesson(Guid id, Guid userId, int topicId, string title, string description, LanguageDirection? languageDirection, IReadOnlyCollection<Card> cards, DateTime createdAt, DateTime updatedAt)
        {
            Id = id;
            UserId = userId;
            TopicId = topicId;
            Title = title;
            Description = description;
            LanguageDirection = languageDirection;
            Cards = cards;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }
    }
}
