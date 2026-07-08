using Application.DTOs.Progress.Responses;

namespace Application.DTOs.Cards.Responses
{
    public record CardWithProgressResponse
    {
        public int Index { get; init; }
        public CardResponse Card { get; init; } = new();
        public CardProgressResponse Progress { get; init; } = new();

    }
}
