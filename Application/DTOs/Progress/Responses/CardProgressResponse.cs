using Domain.Enums;

namespace Application.DTOs.Progress.Responses
{
    public record CardProgressResponse
    {
        public CardProgressStatusType Status { get; init; }
        public int Percentage { get; init; }
        public DateTime? NextRepetitionAt { get; init; }

        public CardProgressResponse()
        {
            Status = CardProgressStatusType.New;
            Percentage = 0;
            NextRepetitionAt = null;
        }
    }
}
