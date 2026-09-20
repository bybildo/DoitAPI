using Application.DTOs.Search.Requests;
using Domain.Entities;

namespace Infrastructure.Persistence.Repositories
{
    public interface ITagRepository
    {
        Task<List<Tag>?> GetListByTextAsync(string text, CancellationToken ct, int limit = 1);
        Task<Tag> GetOrCreateIdAsync(string text, CancellationToken ct);
        Task<List<Tag>> GetOrCreateIdsAsync(List<string> texts, CancellationToken ct);
        Task<List<(Tag Tag, int UsesTotal)>> GetListByTextAsyncForSearch(long userId, SearchRequest searchRequest, CancellationToken ct);
    }
}