using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface ICardRepository
    {
        Task<long> CreateAsync(Card card);
        Task<Card?> GetByIdAsync(long id);
    }
}
