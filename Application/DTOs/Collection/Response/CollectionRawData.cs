using Application.DTOs.Lessons.Responses;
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

        public List<Guid> DirectLessonPublicIds { get; set; } = new();
        public List<ChildCollectionRawData> ChildCollections { get; set; } = new();
    }

    public class ChildCollectionRawData
    {
        public Guid PublicId { get; set; }
        public string Title { get; set; } = string.Empty;
        public int CollectionCount { get; set; }
        public int LessonCount { get; set; }
        public List<Guid> ChildLessonPublicIds { get; set; } = new();
    }
}
