namespace Application.DTOs.Collection.Request
{
    public record UpdateCollectionItemRequest
    {
        public Guid CollectionId { get; init; }
        public List<Guid> LessonIds { get; init; } = new List<Guid>();
        public List<Guid> CollectionIds { get; init; } = new List<Guid>();
    }
}
