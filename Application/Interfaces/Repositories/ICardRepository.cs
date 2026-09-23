using Application.DTOs.Search.Requests;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface ICardRepository
    {
        Task CreateAsync(Card card, CancellationToken ct);
        Task<Card?> GetByIdAsync(long id, CancellationToken ct);
        Task<Card?> GetByIdWithLessonAsync(long userId, long id, CancellationToken ct);
        Task<List<Card>> GetByLessonIdAsync(long lessonId, CancellationToken ct);
        Task DeleteListAsync(List<Card> cards, CancellationToken ct);
        Task<int> GetCountByLessonPublicIdAsync(Guid publicLessonId, CancellationToken ct);
    }
}
