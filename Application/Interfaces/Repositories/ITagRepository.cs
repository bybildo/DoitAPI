using Domain.Entities;

namespace Infrastructure.Persistence.Repositories
{
    public interface ITagRepository
    {
        Task<Tag> GetOrCreateIdAsync(string text, CancellationToken ct);
        Task<List<Tag>> GetOrCreateIdsAsync(List<string> texts, CancellationToken ct);
    }
}