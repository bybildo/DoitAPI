using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IWidgetRepository
    {
        Task<List<string>> GetExistingTargetWordsAsync(CancellationToken ct);
        Task AddDailyWordAsync(DailyWord dailyWord, CancellationToken ct);
        Task AddDailyWordsRangeAsync(IEnumerable<DailyWord> dailyWords, CancellationToken ct);
        Task<DailyWord?> GetDailyWordByDateAsync(DateOnly date, CancellationToken ct);
        Task<DailyWord?> GetUnassignedDailyWordAsync(CancellationToken ct);
        Task<DailyWord?> GetRandomDailyWordAsync(CancellationToken ct);
    }
}
