using Application.DTOs.Progress.Responses;

namespace Application.DTOs.Cards.Responses
{
    public record CardResponse
    {
        public long Id { get; init; }
        public string Term { get; init; }
        public string Definition { get; init; }
    }
}
