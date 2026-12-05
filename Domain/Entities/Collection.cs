using Domain.Constants;
using Domain.Enums;
using Domain.Exceptions;

namespace Domain.Entities
{
    public class Collection
    {
        public long Id { get; set; }
        public Guid PublicId { get; set; } = Guid.NewGuid();

        public long UserId { get; set; }
        public User User { get; set; }

        public string Title { get; set; }
        public string Description { get; set; }
        public string? Password { get; set; }

        public sbyte Level { get; set; } = 0;
        public PrivacyType PrivacyType { get; set; } = PrivacyType.Private;

        public string? ImageUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public long? ParentCollectionId { get; set; }
        public Collection? ParentCollection { get; set; }

        public long? CopyFromId { get; set; }
        public Collection? CopyFrom { get; set; }

        public ICollection<Collection> ChildCollections { get; set; } = new List<Collection>();
        public ICollection<CollectionLesson> CollectionLessons { get; set; } = new List<CollectionLesson>();
        public ICollection<UserCollectionSettings> UserCollectionSettings { get; set; } = new List<UserCollectionSettings>();
        public ICollection<UserCollectionAccess> UserCollectionAccess { get; set; } = new List<UserCollectionAccess>();
        public ICollection<UserCollectionSubscriptions> UserCollectionSubscriptions { get; set; } = new List<UserCollectionSubscriptions>();
        public ICollection<UserCollectionSubscriptions> ChildUserCollectionSubscriptions { get; set; } = new List<UserCollectionSubscriptions>();

        private Collection() { }

        public Collection(string? title, string? description, Collection? parentCollection = null)
        {
            if (string.IsNullOrWhiteSpace(title))
                title = DateTime.Now.ToString("dd.MM.yyyy HH:mm");

            if (title.Length > LessonConstants.MaxTitleLength || title.Length == 0)
                throw new EntityCreationException("Title must be between 2 and" + LessonConstants.MaxTitleLength + " characters.");

            if (description != null && description.Length > LessonConstants.MaxDescriptionLength)
                throw new EntityCreationException("Description must be less than" + LessonConstants.MaxDescriptionLength + " characters.");

            if (parentCollection != null)
                if (parentCollection.Level > CollectionConstants.LastFolderLevelWithSubfolders)
                    throw new EntityCreationException("Parent collection cannot have more than " + CollectionConstants.LastFolderLevelWithSubfolders + " subfolders.");

            Title = title;
            Description = description ?? string.Empty;
            ParentCollection = parentCollection;
            ParentCollectionId = parentCollection?.Id;
            Level = parentCollection == null ? (sbyte)0 : (sbyte)(parentCollection.Level + 1);
        }
    }
}
