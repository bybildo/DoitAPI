using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IUserAuthRepository
    {
        Task AddAsync(User user, CancellationToken ct);
        Task<User?> GetByEmailAsync(string email, CancellationToken ct);
    }
}
