using Domain.Entities.Witdgets;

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

        Task AddDailyPollAsync(DailyPoll poll, CancellationToken ct);
        Task AddDailyPollsRangeAsync(IEnumerable<DailyPoll> polls, CancellationToken ct);
        Task<DailyPoll?> GetDailyPollByDateAsync(DateOnly date, CancellationToken ct);
        Task<DailyPoll?> GetUnassignedDailyPollAsync(CancellationToken ct);
        Task<DailyPoll?> GetRandomDailyPollAsync(CancellationToken ct);
        void Detach(DailyPoll poll);
        Task<int?> GetUserVoteOptionOrderAsync(int pollId, long userId, CancellationToken ct);
        Task AddDailyPollVoteAsync(DailyPollVote vote, CancellationToken ct);
        Task IncrementOptionVotesAsync(int optionId, CancellationToken ct);
    }
}
