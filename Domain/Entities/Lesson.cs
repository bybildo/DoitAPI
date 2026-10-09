using Domain.Constants;
using Domain.Enums;
using Domain.Exceptions;
using Domain.ValueObjects;

namespace Domain.Entities
{
    public class Lesson
    {
        public long Id { get; private set; }
        public Guid PublicId { get; private set; }

        public long UserId { get; private set; }
        public User User { get; private set; }

        public int TopicId { get; private set; }
        public Topic Topic { get; private set; }

        public string Title { get; private set; }
        public string Description { get; private set; }

        public string? Password { get; set; }

        public LanguageDirection? LanguageDirection { get; private set; }

        public List<Card> Cards { get; private set; } = new();
        public int CardsCount { get; set; }

        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; set; }

        public PrivacyType Privacy { get; private set; } = PrivacyType.Private;
        public string? ImageUrl { get; set; }
        public bool IsHavePictures { get; set; } = false;

        public long? CopyFromId { get; set; }
        public Lesson? CopyFrom { get; set; }

        public ICollection<LessonTag> LessonTags { get; private set; } = new List<LessonTag>();
        public ICollection<UserLessonSettings> UserLessonSettings { get; private set; } = new List<UserLessonSettings>();
        public ICollection<CollectionLesson> CollectionLessons { get; private set; } = new List<CollectionLesson>();
        public ICollection<UserLessonAccess> UserLessonAccess { get; private set; } = new List<UserLessonAccess>();

        public int AllTimeScore { get; private set; } = 0;
        public int TrendingScore { get; private set; } = 0;

        public bool HasSentences { get; set; } = false;

        public DateTime? DeletedAt { get; set; }

        private Lesson() { }

        public Lesson(Guid lessonId, long? userId, string title, string description, int topicId, List<Card> cards,
            PrivacyType privacy, string? passwordHash, string? fromLanguage, string? toLanguage, List<LessonTag> lessonTags)
        {
            if (lessonId == Guid.Empty)
                throw new InternalServerException("Lesson ID is empty");

            if (userId == null || userId <= 0)
                throw new EntityCreationException(DomainErrors.EmptyUserId);

            ValidateBasicDetails(title, description, topicId, fromLanguage, toLanguage);

            if (privacy == PrivacyType.ByPassword && string.IsNullOrWhiteSpace(passwordHash))
                throw new EntityCreationException(DomainErrors.PasswordRequired);

            if (cards == null || cards.Count == 0)
                throw new EntityCreationException(DomainErrors.EmptyCards);

            if (cards.Count > LessonConstants.MaxCardsLength)
                throw new EntityCreationException(DomainErrors.MaxCardsCountExceeded, LessonConstants.MaxCardsLength);

            if (lessonTags != null && lessonTags.Count > LessonConstants.MaxTagsLength)
                throw new EntityCreationException(DomainErrors.MaxTagCount);

            this.PublicId = lessonId;
            this.UserId = userId.Value;
            this.Title = title.Trim();
            this.Description = description?.Trim() ?? string.Empty;
            this.TopicId = topicId;
            this.Privacy = privacy;
            this.Password = privacy == PrivacyType.ByPassword ? passwordHash : null;

            if (topicId == SystemTopicIds.Language)
                this.LanguageDirection = new LanguageDirection(fromLanguage, toLanguage);

            this.Cards.AddRange(cards);
            this.LessonTags = lessonTags ?? new List<LessonTag>();

            this.CreatedAt = DateTime.UtcNow;
            this.UpdatedAt = DateTime.UtcNow;
        }

        public void UpdateDetails(string title, string description, int topicId, PrivacyType privacy, string? passwordHash, string? imageUrl,
        string? fromLanguage, string? toLanguage)
        {
            ValidateBasicDetails(title, description, topicId, fromLanguage, toLanguage);

            if (privacy == PrivacyType.ByPassword && string.IsNullOrWhiteSpace(passwordHash))
                throw new EntityCreationException(DomainErrors.PasswordRequired);

            this.Title = title.Trim();
            this.Description = description?.Trim() ?? string.Empty;
            this.TopicId = topicId;
            this.Privacy = privacy;
            this.Password = privacy == PrivacyType.ByPassword ? passwordHash : null;
            this.ImageUrl = imageUrl ?? string.Empty;

            if (topicId == SystemTopicIds.Language)
                this.LanguageDirection = new LanguageDirection(fromLanguage, toLanguage);
            else
                this.LanguageDirection = null;

            this.UpdatedAt = DateTime.UtcNow;
        }

        private void ValidateBasicDetails(string title, string description, int topicId, string? fromLanguage, string? toLanguage)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new EntityCreationException(DomainErrors.TitleEmpty);

            if (title.Trim().Length > LessonConstants.MaxTitleLength)
                throw new EntityCreationException(DomainErrors.TitleLengthOutOfRange, LessonConstants.MaxTitleLength);

            if (!string.IsNullOrWhiteSpace(description) && description.Trim().Length > LessonConstants.MaxDescriptionLength)
                throw new EntityCreationException(DomainErrors.DescriptionLengthOutOfRange, LessonConstants.MaxDescriptionLength);

            if (topicId == SystemTopicIds.Language && (fromLanguage == null || toLanguage == null))
                throw new EntityCreationException(DomainErrors.LanguagesRequiredForLanguageTopic);

            if (topicId == SystemTopicIds.Language && (!SupportedLanguages.IsSupported(fromLanguage) || !SupportedLanguages.IsSupported(toLanguage)))
                throw new EntityCreationException(DomainErrors.LanguageNotSupported);
        }
    }
}