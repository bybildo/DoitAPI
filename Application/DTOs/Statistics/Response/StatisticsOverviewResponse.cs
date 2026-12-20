using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Statistics.Response
{
    public record StatisticsOverviewResponse
    {
        [Required] public int ViewedLessonsCount { get; init; }
        [Required] public int CreatedLessonsCount { get; init; }
        [Required] public int InteractedCardsCount { get; init; }
        [Required] public int LearnedCardsCount { get; init; }
        [Required] public int TotalFsrsSessionsCount { get; init; }
        [Required] public double TotalEnergySpent { get; init; }
        [Required] public int LongestStreak { get; init; }
        [Required] public int ActiveDaysCount { get; init; }

        [Required] public CardsProgressDistributionDto CardsProgress { get; init; } = new();
        [Required] public FutureDueForecastDto FutureDue { get; init; } = new();

        [Required] public FlameTotalsDto FlameTotals { get; init; } = new();

        [Required] public double RetentionRate { get; init; }
        [Required] public List<WeekdayActivityDto> WeekdayActivity { get; init; } = [];
        [Required] public List<HourlyActivityDto> HourlyActivity { get; init; } = [];
        public MostActiveDayDto? MostActiveDay { get; init; }

        [Required] public List<TopLessonStatisticDto> TopLessons { get; init; } = []; 
    }

    public record CardsProgressDistributionDto
    {
        [Required] public int NewCount { get; init; }
        [Required] public int LearningCount { get; init; }
        [Required] public int LearnedCount { get; init; }
    }

    public record FutureDueForecastDto
    {
        [Required] public int TomorrowCount { get; init; }
        [Required] public int NextWeekCount { get; init; }
        [Required] public int NextMonthCount { get; init; }
    }

    public record FlameTotalsDto
    {
        [Required] public int SparkCount { get; init; }
        [Required] public int FlameCount { get; init; }
        [Required] public int MaxFlameCount { get; init; }
        [Required] public int FrozenCount { get; init; }
    }

    public record WeekdayActivityDto
    {
        [Required] public int DayOfWeek { get; init; }
        [Required] public int CardsCount { get; init; }
        [Required] public double EnergySpent { get; init; }
    }

    public record HourlyActivityDto
    {
        [Required] public int Hour { get; init; }
        [Required] public int CardsCount { get; init; }
    }

    public record MostActiveDayDto
    {
        [Required] public DateOnly Date { get; init; }
        [Required] public int CardsCount { get; init; }
        [Required] public double EnergySpent { get; init; }
        [Required] public int StudyTimeSeconds { get; init; }
    }

    public record TopLessonStatisticDto
    {
        [Required] public Guid LessonPublicId { get; init; }
        [Required] public string Title { get; init; } = string.Empty;
        [Required] public double TotalEnergySpent { get; init; }
        [Required] public int TotalSessionsCount { get; init; }
    }
}
