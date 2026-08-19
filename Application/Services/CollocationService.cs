using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Utils;
using Domain.Entities;
using System.Text.RegularExpressions;

namespace Application.Services
{
    public class CollocationService : ICollocationService
    {
        private readonly ICollocationRepository _collocationRepository;

        public CollocationService(ICollocationRepository collocationRepository)
        {
            _collocationRepository = collocationRepository;
        }

        public async Task<Collocation> GetOrCreateAsync(string text, CancellationToken ct)
        {
            var normalizedText = StringUtils.GetNormilizedCollocation(text);
            return await _collocationRepository.GetOrCreateIdAsync(normalizedText, ct);
        }

        public async Task<List<Collocation>> GetOrCreateAsync(IEnumerable<string> texts, CancellationToken ct)
        {
            var normalizedTexts = Normalize(texts);
            return await _collocationRepository.GetOrCreateIdsAsync(normalizedTexts, ct);
        }

        public async Task<Dictionary<string, Collocation>> GetOrCreateMapAsync(IEnumerable<string> texts, CancellationToken ct)
        {
            var originalTexts = texts.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();
            var normalizedTexts = originalTexts.Select(StringUtils.GetNormilizedCollocation).Distinct().ToList();

            var collocationMap = await _collocationRepository.GetOrCreateMapIdsAsync(normalizedTexts, ct);

            return originalTexts.ToDictionary(x => x, x => collocationMap[StringUtils.GetNormilizedCollocation(x)]);
        }

        public async Task<Dictionary<string, Collocation>> GetOrCreateMapWithAudioAsync(IEnumerable<string> texts, string fromLanguageCode, string toLanguageCode, CancellationToken ct)
        {
            var originalTexts = texts.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();
            var normalizedTexts = originalTexts.Select(StringUtils.GetNormilizedCollocation).Distinct().ToList();

            var collocationMap = await _collocationRepository.GetOrCreateMapIdsWithAudioAsync(normalizedTexts, fromLanguageCode, toLanguageCode, ct);

            return originalTexts.ToDictionary(x => x, x => collocationMap[StringUtils.GetNormilizedCollocation(x)]);
        }

        private static List<string> Normalize(IEnumerable<string> texts)
        {
            return texts
                  .Select(StringUtils.GetNormilizedCollocation)
                  .Where(x => !string.IsNullOrWhiteSpace(x))
                  .Distinct()
                  .ToList();
        }
    }
}