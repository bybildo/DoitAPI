namespace Application.DTOs.Internal
{
    public record CollectionStatsDto
    {
        public int LessonCount { get; init; }
        public int CardCount { get; init; }
        public int FsrsDueCount { get; init; }
        public int FsrsNewCount { get; init; }
        public FsrsProgressPercentDto? FsrsProgressPercent { get; init; } = new();
    }
}