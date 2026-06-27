namespace Application.Interfaces.Repositories
{
    public interface ICollocationRepository
    {
        Task<long> GetOrCreateIdAsync(string text);
        Task<List<long>> GetOrCreateIdsAsync(List<string> texts);
        Task<Dictionary<string, long>> GetOrCreateMapIdsAsync(List<string> texts);
    }
}
