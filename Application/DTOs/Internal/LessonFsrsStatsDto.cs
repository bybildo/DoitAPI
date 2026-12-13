using Application.DTOs.Internal;

public record LessonFsrsStatsDto
{
    public int FsrsDueCount { get; init; }
    public int FsrsNewCount { get; init; }
    public FsrsProgressPercentDto FsrsProgressPercent { get; init; } = new();
    public DeadlineProgressPercentDto? DeadlineProgressPercent { get; init; }
}