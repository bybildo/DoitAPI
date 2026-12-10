using Application.DTOs.Lessons.Responses;
using DocumentFormat.OpenXml.Presentation;
using Domain.Enums;

namespace Application.DTOs.Collection.Response
{
    public class CollectionRawData
    {
        public long Id { get; set; }
        public Guid PublicId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public Guid? ParentPublicId { get; set; }
        public int CollectionCount { get; set; }
        public int LessonCount { get; set; }
        public PrivacyType PrivacyType { get; set; }
        public long UserId { get; set; }
        public List<long> AllowedUserIds { get; set; } = new();
        public TitleGuidResponse? TitleGuidResponse { get; set; }

        public string ImageUrl { get; set; }
        public bool IsFavorite { get; set; }
        public Guid? AuthorId { get; set; }
        public string AuthorName { get; set; }
        public string AuthorUrl { get; set; }
        public bool IsAuthor { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? LastOpenedAt { get; set; }

        public List<Guid> DirectLessonPublicIds { get; set; } = new();
        public List<ChildCollectionRawData> ChildCollections { get; set; } = new();

        public bool HasSentences { get; set; }
        public bool HasWords { get; set; }
        public bool HasLanguageAudio { get; set; }
        public bool HasLanguageWordsAudio { get; set; }
    }

    public class ChildCollectionRawData
    {
        public Guid PublicId { get; set; }
        public string Title { get; set; } = string.Empty;
        public int CollectionCount { get; set; }
        public int LessonCount { get; set; }
        public List<Guid> ChildLessonPublicIds { get; set; } = new();
        public required bool IsAuthor {get; set;}
        public required PrivacyType PrivacyType { get; set; }

        public DateTime? UpdatedAt { get; init; }
        public DateTime? OpenedAt { get; init; }
        public string? ImageUrl { get; init; }

        public bool IsSubscribe { get; init; }
    }
}
