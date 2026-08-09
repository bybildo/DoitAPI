using Application.DTOs.Lessons.Requests;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class CollocationRepository : ICollocationRepository
    {
        private readonly AppDbContext _dbContext;

        public CollocationRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Collocation> GetOrCreateIdAsync(string text, CancellationToken ct)
        {
            var existingCollocation = await _dbContext.Collocations
                .FirstOrDefaultAsync(x => x.Text == text);

            if (existingCollocation != null)
                return existingCollocation;

            Collocation collocation = new Collocation(text);
            _dbContext.Collocations.Add(collocation);
            await _dbContext.SaveChangesAsync(ct);

            return collocation;
        }

        public async Task<List<Collocation>> GetOrCreateIdsAsync(List<string> texts, CancellationToken ct)
        {
            var collocationMap = await GetOrCreateMapIdsAsync(texts, ct);
            return texts.Select(t => collocationMap[t]).ToList();
        }

        public async Task<Dictionary<string, Collocation>> GetOrCreateMapIdsAsync(List<string> texts, CancellationToken ct)
        {
            var query = _dbContext.Collocations.AsQueryable();
            return await ProcessCollocationsAsync(query, texts, ct);
        }

        public async Task<Dictionary<string, Collocation>> GetOrCreateMapIdsWithAudioAsync(List<string> texts, string fromLanguageCode, string toLanguageCode, CancellationToken ct)
        {
            var query = _dbContext.Collocations
                .Include(x => x.CollocationAudios.Where(a => a.SpeechLanguageCode == fromLanguageCode || a.SpeechLanguageCode == toLanguageCode));

            return await ProcessCollocationsAsync(query, texts, ct);
        }

        private async Task<Dictionary<string, Collocation>> ProcessCollocationsAsync(IQueryable<Collocation> query, List<string> texts, CancellationToken ct)
        {
            var distinctTexts = texts.Where(t => !string.IsNullOrWhiteSpace(t)).Distinct().ToList();

            var existingCollocations = await query
                .Where(x => distinctTexts.Contains(x.Text))
                .ToListAsync(ct);

            var collocationMap = existingCollocations.ToDictionary(x => x.Text, x => x);

            var missingTexts = distinctTexts.Where(t => !collocationMap.ContainsKey(t)).ToList();

            if (missingTexts.Any())
            {
                var newCollocations = missingTexts.Select(t => new Collocation(t)).ToList();
                _dbContext.Collocations.AddRange(newCollocations);

                foreach (var col in newCollocations)
                {
                    collocationMap[col.Text] = col;
                }
            }

            return collocationMap;
        }
    }
}
