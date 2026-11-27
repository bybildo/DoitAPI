namespace Application.DTOs.Internal
{
    public record MasteryProgressPercentDto
    {
        public byte Memorization { get; init; }
        public byte FsrsReview { get; init; }
        public byte FsrsLearning { get; init; }
        public byte FsrsRelearning { get; init; }
    }
}
