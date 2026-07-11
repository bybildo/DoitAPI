using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface ICardRepository
    {
        Task CreateAsync(Card card, CancellationToken ct);
        Task<Card?> GetByIdAsync(long id, CancellationToken ct);
        Task<List<Card>> GetByLessonIdAsync(Guid lessonId, CancellationToken ct);
    }
}
