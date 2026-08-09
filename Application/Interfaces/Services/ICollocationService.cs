using Domain.Entities;

namespace Application.Interfaces.Services
{
    public interface ICollocationService
    {
        Task<Collocation> GetOrCreateAsync(string text, CancellationToken ct);
        Task<List<Collocation>> GetOrCreateAsync(IEnumerable<string> texts, CancellationToken ct);
        Task<Dictionary<string, Collocation>> GetOrCreateMapAsync(IEnumerable<string> texts, CancellationToken ct);
        Task<Dictionary<string, Collocation>> GetOrCreateMapWithAudioAsync(IEnumerable<string> texts, string fromLanguageCode, string toLanguageCode, CancellationToken ct);
    }
}
