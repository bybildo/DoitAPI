using Application.DTOs.Internal;

public record LessonFsrsStatsDto
{
    public int FsrsDueCount { get; init; }
    public int FsrsNewCount { get; init; }
    public MasteryProgressPercentDto MasteryProgressPercent { get; init; } = new();
}