using Application.DTOs.Search.Requests;
using DocumentFormat.OpenXml.Spreadsheet;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class TagRepository : ITagRepository
    {
        private readonly AppDbContext _dbContext;

        public TagRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Tag>?> GetListByTextAsync(string text, CancellationToken ct, int limit = 1)
        {
            if (limit < 1) return null;
            if (string.IsNullOrEmpty(text)) text = "";

            var tags = await _dbContext.Tags
                .Where(x => EF.Functions.ILike(x.Text, $"%{text}%"))
                .OrderByDescending(x => EF.Functions.ILike(x.Text, text))
                .ThenBy(x => x.Text)
                .Take(limit)
                .ToListAsync(ct);

            if (tags.Count > 0 || text.Length > 0)
                return tags;

            return await _dbContext.Tags
                .OrderBy(x => x.Id)
                .Take(limit)
                .ToListAsync(ct);
        }

        public async Task<Tag> GetOrCreateIdAsync(string text, CancellationToken ct)
        {
            var existingTag = await _dbContext.Tags
                .FirstOrDefaultAsync(x => x.Text == text);

            if (existingTag != null)
                return existingTag;

            Tag tag = new Tag(text);
            _dbContext.Tags.Add(tag);

            return tag;
        }

        public async Task<List<Tag>> GetOrCreateIdsAsync(List<string> texts, CancellationToken ct)
        {
            if (texts == null || !texts.Any()) return new List<Tag>();

            var tagMap = await GetOrCreateMapIdsAsync(texts, ct);
            return texts.Select(t => tagMap[t]).ToList();
        }

        public async Task<Dictionary<string, Tag>> GetOrCreateMapIdsAsync(List<string> texts, CancellationToken ct)
        {
            var distinctTexts = texts.Distinct().ToList();

            var existingTags = await _dbContext.Tags
                .Where(x => distinctTexts.Contains(x.Text))
                .ToListAsync(ct);

            var tagMap = existingTags.ToDictionary(x => x.Text, x => x);

            var missingTexts = distinctTexts.Where(t => !tagMap.ContainsKey(t)).ToList();

            if (missingTexts.Any())
            {
                var newTags = missingTexts.Select(t => new Tag(t)).ToList();
                _dbContext.Tags.AddRange(newTags);

                foreach (var col in newTags)
                {
                    tagMap[col.Text] = col;
                }
            }

            return tagMap;
        }

        public async Task<List<(Tag Tag, int UsesTotal)>> GetListByTextAsyncForSearch(long userId, SearchRequest searchRequest, CancellationToken ct)
        {
            var text = searchRequest.Text.Trim();

            var query = _dbContext.Tags
                .Where(x => EF.Functions.ILike(x.Text, $"%{text}%"));

            if (searchRequest.InteractedOnly)
                query = query.Where(tag => tag.LessonTags.Any(lt =>
                    lt.Lesson.UserLessonSettings.Any(s => s.UserId == userId)));

            var result = query.Select(tag => new
            {
                Tag = tag,
                UsesTotal = searchRequest.InteractedOnly
                    ? tag.LessonTags.Count(lt => lt.Lesson.UserLessonSettings.Any(s => s.UserId == userId))
                    : tag.UsesTotal,
                Relevance =
                    tag.Text.ToLower() == text.ToLower() ? 0 :
                    tag.Text.ToLower().StartsWith(text.ToLower()) ? 1 : 2
            });

            result = result
                .OrderBy(x => x.Relevance)
                .ThenByDescending(x => x.UsesTotal);

            if (searchRequest.Skip > 0)
                result = result.Skip(searchRequest.Skip);

            if (searchRequest.Take > 0)
                result = result.Take(searchRequest.Take);

            var data = await result.ToListAsync(ct);

            return data.Select(x => (x.Tag, x.UsesTotal)).ToList();
        }
    }
}
