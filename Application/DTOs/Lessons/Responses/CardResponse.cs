using Application.DTOs.Progress.Responses;

namespace Application.DTOs.Lessons.Responses
{
    public record CardResponse
    {
        public int Index { get; init; }
        public string Term { get; init; }
        public string Definition { get; init; }
        public CardProgressResponse Progress { get; init; } = new();
    }
}
