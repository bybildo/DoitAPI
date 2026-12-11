using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface ICollocationRepository
    {
        Task<List<Collocation>> GetByIdsWithAudiosAsync(IReadOnlyCollection<long> ids, CancellationToken ct);
        Task<Collocation> GetOrCreateIdAsync(string text, CancellationToken ct);
        Task<List<Collocation>> GetOrCreateIdsAsync(List<string> texts, CancellationToken ct);
        Task<Dictionary<string, Collocation>> GetOrCreateMapIdsAsync(List<string> texts, CancellationToken ct);
        Task<Dictionary<string, Collocation>> GetOrCreateMapIdsWithAudioAsync(List<string> texts, string fromLanguageCode, string toLanguageCode, CancellationToken ct);
    }
}
