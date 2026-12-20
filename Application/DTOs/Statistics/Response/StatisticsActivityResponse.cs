using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Statistics.Response
{
    public record StatisticsActivityResponse
    {
        [Required] public List<DailyCardsBarDto> CardsHistory { get; init; } = [];
        [Required] public List<DailyEnergyPointDto> EnergyHistory { get; init; } = [];
        [Required] public List<DailyStudyTimePointDto> StudyTimeHistory { get; init; } = [];
        [Required] public List<DailyRetentionPointDto> RetentionHistory { get; init; } = [];
        [Required] public bool IsMonthlyGrouped { get; init; }
    }

    public record DailyCardsBarDto
    {
        [Required] public DateOnly Date { get; init; }
        [Required] public int NewCardsCount { get; init; }
        [Required] public int ReviewedCardsCount { get; init; }
    }

    public record DailyEnergyPointDto
    {
        [Required] public DateOnly Date { get; init; }
        [Required] public double EnergySpent { get; init; }
        [Required] public double DailyEnergyGoal { get; init; }
    }

    public record DailyStudyTimePointDto
    {
        [Required] public DateOnly Date { get; init; }
        [Required] public int StudyTimeSeconds { get; init; }
    }

    public record DailyRetentionPointDto
    {
        [Required] public DateOnly Date { get; init; }
        [Required] public double RetentionRate { get; init; }
        [Required] public int TotalAnswersCount { get; init; }
    }
}
