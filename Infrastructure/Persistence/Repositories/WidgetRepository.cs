using Application.Interfaces.Repositories;
using Domain.Entities.Witdgets;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class WidgetRepository : IWidgetRepository
    {
        private AppDbContext _dbContext;
        public WidgetRepository(AppDbContext appDbContext)
        {
            _dbContext = appDbContext;
        }

        public Task AddDailyWordAsync(DailyWord dailyWord, CancellationToken ct)
        {
            _dbContext.DailyWords.Add(dailyWord);
            return Task.CompletedTask;
        }

        public Task AddDailyWordsRangeAsync(IEnumerable<DailyWord> dailyWords, CancellationToken ct)
        {
            _dbContext.DailyWords.AddRange(dailyWords);
            return Task.CompletedTask;
        }

        public async Task<List<string>> GetExistingTargetWordsAsync(CancellationToken ct)
        {
            return await _dbContext.DailyWords
                .AsNoTracking()
                .Select(x => x.TargetWord)
                .ToListAsync(ct);
        }

        public async Task<DailyWord?> GetDailyWordByDateAsync(DateOnly date, CancellationToken ct)
        {
            return await _dbContext.DailyWords.AsNoTracking().FirstOrDefaultAsync(x => x.Date == date, ct);
        }

        public async Task<DailyWord?> GetUnassignedDailyWordAsync(CancellationToken ct)
        {
            return await _dbContext.DailyWords.Where(x => x.Date == null).OrderBy(x => x.Id).FirstOrDefaultAsync(ct);
        }

        public async Task<DailyWord?> GetRandomDailyWordAsync(CancellationToken ct)
        {
            return await _dbContext.DailyWords.AsNoTracking().OrderBy(_ => EF.Functions.Random()).FirstOrDefaultAsync(ct);
        }

        public Task AddDailyPollAsync(DailyPoll poll, CancellationToken ct)
        {
            _dbContext.DailyPolls.Add(poll);
            return Task.CompletedTask;
        }

        public Task AddDailyPollsRangeAsync(IEnumerable<DailyPoll> polls, CancellationToken ct)
        {
            _dbContext.DailyPolls.AddRange(polls);
            return Task.CompletedTask;
        }

        public async Task<DailyPoll?> GetDailyPollByDateAsync(DateOnly date, CancellationToken ct)
        {
            return await _dbContext.DailyPolls.AsNoTracking().Include(x => x.Options).FirstOrDefaultAsync(x => x.Date == date, ct);
        }

        public async Task<DailyPoll?> GetUnassignedDailyPollAsync(CancellationToken ct)
        {
            return await _dbContext.DailyPolls.Include(x => x.Options).Where(x => x.Date == null).OrderBy(x => x.Id).FirstOrDefaultAsync(ct);
        }

        public async Task<DailyPoll?> GetRandomDailyPollAsync(CancellationToken ct)
        {
            return await _dbContext.DailyPolls.AsNoTracking().Include(x => x.Options).OrderBy(_ => EF.Functions.Random()).FirstOrDefaultAsync(ct);
        }

        public void Detach(DailyPoll poll)
        {
            _dbContext.Entry(poll).State = EntityState.Detached;
            foreach (var option in poll.Options)
            {
                _dbContext.Entry(option).State = EntityState.Detached;
            }
        }

        public async Task<int?> GetUserVoteOptionOrderAsync(int pollId, long userId, CancellationToken ct)
        {
            return await _dbContext.DailyPollVotes.AsNoTracking().Where(v => v.DailyPollId == pollId && v.UserId == userId).Select(v => (int?)v.DailyPollOption.Order).FirstOrDefaultAsync(ct);
        }

        public Task AddDailyPollVoteAsync(DailyPollVote vote, CancellationToken ct)
        {
            _dbContext.DailyPollVotes.Add(vote);
            return Task.CompletedTask;
        }

        public async Task IncrementOptionVotesAsync(int optionId, CancellationToken ct)
        {
            await _dbContext.DailyPollOptions.Where(o => o.Id == optionId).ExecuteUpdateAsync(s => s.SetProperty(o => o.VotesCount, o => o.VotesCount + 1), ct);
        }
    }
}
