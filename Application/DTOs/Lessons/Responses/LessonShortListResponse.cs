namespace Application.DTOs.Lessons.Responses
{
    public record LessonsShortListResponse
    {
        public Guid Id { get; init; }
        public string Title { get; init; }
        public string Description { get; init; }
        public string Topic { get; init; }
        public int CardsCount { get; init; }
    }
}
