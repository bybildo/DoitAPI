using Application.Interfaces.Repositories;
using Domain.Entities;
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
    }
}
