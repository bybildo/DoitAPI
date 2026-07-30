using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface ITopicRepository
    {
        Task<Topic?> GetByCardIdAsync(long cardId, CancellationToken ct);
        Task<Topic?> GetByNameAsync(string text, CancellationToken ct);
        Task AddAsync(Topic topic, CancellationToken ct);
        Task<List<Topic>?> GetListByTextAsync(string text, CancellationToken ct, int limit = 1);
    }
}
