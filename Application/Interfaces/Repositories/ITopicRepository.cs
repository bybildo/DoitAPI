using Application.DTOs.Search.Requests;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface ITopicRepository
    {
        Task<Topic?> GetByCardIdAsync(long cardId, CancellationToken ct);
        Task<Topic?> GetByNameAsync(string text, CancellationToken ct);
        Task AddAsync(Topic topic, CancellationToken ct);
        Task<List<Topic>?> GetListByTextAsync(string text, CancellationToken ct, int limit = 1);
        Task<List<(Topic Topic, int UsesTotal)>> GetListByTextAsyncForSearch(long userId, SearchRequest searchRequest, CancellationToken ct);
    }
}
