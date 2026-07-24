using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface ITopicRepository
    {
        Task<Topic?> GetByCardIdAsync(long cardId, CancellationToken ct);
        Task<int?> GetIdAsync(string text, CancellationToken ct);
        Task AddAsync(string text, CancellationToken ct);
        Task<List<Topic>?> GetListByTextAsync(string text, CancellationToken ct, int limit = 1);
    }
}
