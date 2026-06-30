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

        public async Task<long> GetOrCreateIdAsync(string text, CancellationToken ct)
        {
            var existingCollocation = await _dbContext.Collocations
                .FirstOrDefaultAsync(x => x.Text == text);

            if (existingCollocation != null)
                return existingCollocation.Id;

            Collocation collocation = new Collocation(text);
            _dbContext.Collocations.Add(collocation);
            await _dbContext.SaveChangesAsync(ct);

            return collocation.Id;
        }

        public async Task<List<long>> GetOrCreateIdsAsync(List<string> texts, CancellationToken ct)
        {
            var idMap = await GetOrCreateMapIdsAsync(texts, ct);
            return texts.Select(t => idMap[t]).ToList();
        }

        public async Task<Dictionary<string, long>> GetOrCreateMapIdsAsync(List<string> texts, CancellationToken ct)
        {
            var distinctTexts = texts.Distinct().ToList();

            var existingCollocations = await _dbContext.Collocations
                .Where(x => distinctTexts.Contains(x.Text))
                .ToListAsync();

            var idMap = existingCollocations.ToDictionary(x => x.Text, x => x.Id);

            var missingTexts = distinctTexts.Where(t => !idMap.ContainsKey(t)).ToList();

            if (missingTexts.Any())
            {
                var newCollocations = missingTexts.Select(t => new Collocation(t)).ToList();
                _dbContext.Collocations.AddRange(newCollocations);
                await _dbContext.SaveChangesAsync(ct);

                foreach (var col in newCollocations)
                {
                    idMap[col.Text] = col.Id;
                }
            }

            return idMap;
        }
    }
}
