namespace Application.Interfaces.Repositories
{
    public interface ICollocationRepository
    {
        Task<long> GetOrCreateIdAsync(string text, CancellationToken ct);
        Task<List<long>> GetOrCreateIdsAsync(List<string> texts, CancellationToken ct);
        Task<Dictionary<string, long>> GetOrCreateMapIdsAsync(List<string> texts, CancellationToken ct);
    }
}
