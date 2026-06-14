using Domain.Constants;
using Domain.Exceptions;
using Domain.ValueObjects;

namespace Domain.Entities
{
    public class Lesson
    {
        public Guid Id { get; private set; }
        public Guid UserId { get; private set; }
        public string Title { get; private set; }
        public string Description { get; private set; }
        public string Topic { get; private set; }
        public LanguageDirection? LanguageDirection { get; private set; }
        public IReadOnlyCollection<Card> Cards { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        private const string _topicLanguage = "Language";

        public Lesson() { }

        public Lesson(Guid userId, string title, string description, string topic, List<Card> cards, string? fromLanguage = null, string? toLanguage = null)
        {
            if (userId == Guid.Empty)
                throw new EntityCreationException(DomainErrors.EmptyUserId);

            if (string.IsNullOrWhiteSpace(title) || title.Trim().Length > LessonConstants.MaxTitleLength)
                throw new EntityCreationException(DomainErrors.TitleLengthOutOfRange, LessonConstants.MaxTitleLength);

            if (string.IsNullOrWhiteSpace(description) || description.Trim().Length > LessonConstants.MaxDescriptionLength)
                throw new EntityCreationException(DomainErrors.DescriptionLengthOutOfRange, LessonConstants.MaxDescriptionLength);

            if (string.IsNullOrWhiteSpace(topic))
                throw new EntityCreationException(DomainErrors.EmptyTopic);

            if (topic != _topicLanguage && (fromLanguage != null || toLanguage != null))
                throw new EntityCreationException(DomainErrors.LanguagesNotAllowedForTopic);

            if (topic == _topicLanguage && (fromLanguage == null || toLanguage == null))
                throw new EntityCreationException(DomainErrors.LanguagesRequiredForLanguageTopic);

            if (cards == null || cards.Count == 0)
                throw new EntityCreationException(DomainErrors.EmptyCards);

            if (cards.Count > LessonConstants.MaxCardsLength)
                throw new EntityCreationException(DomainErrors.MaxCardsCountExceeded, LessonConstants.MaxCardsLength);

            if (topic == _topicLanguage)
                this.LanguageDirection = new LanguageDirection(fromLanguage, toLanguage);
            else
                this.LanguageDirection = null;

            this.Id = Guid.NewGuid();
            this.UserId = userId;
            this.Title = title.Trim();
            this.Description = description.Trim();
            this.Topic = topic;
            this.Cards = cards;
            this.CreatedAt = DateTime.UtcNow;
            this.UpdatedAt = DateTime.UtcNow;
        }

        public Lesson(Guid id, Guid userId, string title, string description, string topic, LanguageDirection? languageDirection, IReadOnlyCollection<Card> cards, DateTime createdAt, DateTime updatedAt)
        {
            this.Id = id;
            this.UserId = userId;
            this.Title = title;
            this.Description = description;
            this.Topic = topic;
            this.LanguageDirection = languageDirection;
            this.Cards = cards;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
        }
    }
}
