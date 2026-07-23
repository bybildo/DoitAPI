using Domain.Constants;
using Domain.Enums;
using Domain.Exceptions;
using Domain.ValueObjects;

namespace Domain.Entities
{
    public class Lesson
    {
        public Guid Id { get; private set; }

        public Guid UserId { get; private set; }
        public User User { get; private set; }

        public int TopicId { get; private set; }
        public Topic Topic { get; private set; }

        public string Title { get; private set; }
        public string Description { get; private set; }

        public LanguageDirection? LanguageDirection { get; private set; }

        private readonly List<Card> _cards = new();
        public IReadOnlyCollection<Card> Cards => _cards.AsReadOnly();

        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        public PrivacyType Privacy { get; init; } = PrivacyType.Private;
        public ICollection<LessonTag> LessonTags { get; init; } = [];

        private Lesson() { }

        public Lesson(Guid lessonId, Guid userId, string title, string description, int topicId, List<Card> cards,
            string? fromLanguage = null, string? toLanguage = null, List<LessonTag> lessonTags = null)
        {
            if (lessonId == Guid.Empty)
                throw new InternalServerException("Lesson ID is empty");

            if (userId == Guid.Empty)
                throw new EntityCreationException(DomainErrors.EmptyUserId);

            if (string.IsNullOrWhiteSpace(title))
                throw new EntityCreationException(DomainErrors.TitleEmpty);

            if (title.Trim().Length > LessonConstants.MaxTitleLength)
                throw new EntityCreationException(DomainErrors.TitleLengthOutOfRange, LessonConstants.MaxTitleLength);

            if (!string.IsNullOrWhiteSpace(description) && description.Trim().Length > LessonConstants.MaxDescriptionLength)
                throw new EntityCreationException(DomainErrors.DescriptionLengthOutOfRange, LessonConstants.MaxDescriptionLength);

            if (topicId != SystemTopicIds.Language && (fromLanguage != null || toLanguage != null))
                throw new EntityCreationException(DomainErrors.LanguagesNotAllowedForTopic);

            if (topicId == SystemTopicIds.Language && (fromLanguage == null || toLanguage == null))
                throw new EntityCreationException(DomainErrors.LanguagesRequiredForLanguageTopic);

            if (topicId == SystemTopicIds.Language && (!SupportedLanguages.IsSupported(fromLanguage) || !SupportedLanguages.IsSupported(toLanguage)))
                throw new EntityCreationException(DomainErrors.LanguageNotSupported);

            if (cards == null || cards.Count == 0)
                throw new EntityCreationException(DomainErrors.EmptyCards);

            if (cards.Count > LessonConstants.MaxCardsLength)
                throw new EntityCreationException(DomainErrors.MaxCardsCountExceeded, LessonConstants.MaxCardsLength);

            if (lessonTags != null && lessonTags.Count > LessonConstants.MaxTagsLength)
                throw new EntityCreationException(DomainErrors.MaxTagCount);

            if (topicId == SystemTopicIds.Language)
                this.LanguageDirection = new LanguageDirection(fromLanguage, toLanguage);
            else
                this.LanguageDirection = null;

            this.Id = lessonId;
            this.UserId = userId;
            this.Title = title.Trim();
            this.Description = description.Trim();
            this.TopicId = topicId;
            _cards.AddRange(cards);
            this.CreatedAt = DateTime.UtcNow;
            this.UpdatedAt = DateTime.UtcNow;
            this.LessonTags = lessonTags;
        }
    }
}
