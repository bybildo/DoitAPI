namespace Application.DTOs.Collection.Response
{
    public record ShortCollectionRawData
    {
        public Guid Id { get; init; }
        public string Title { get; init; } = string.Empty;
        public int LessonCount { get; init; }
        public int CollectionCount { get; init; }
        public DateTime UpdatedAt { get; init; }
        public DateTime? OpenedAt { get; init; }
        public bool? IsAdded { get; init; }
        public string? ImageUrl { get; init; }
    }
}
