using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _dbContext;

        public UserRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Guid> AddAsync(User user, CancellationToken ct)
        {
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync(ct);
            return user.Id;
        }

        public async Task<User?> GetByEmailAsync(string email, CancellationToken ct)
        {
            return await _dbContext.Users.FirstOrDefaultAsync(x => x.Email == email, ct);
        }

        public async Task<bool> IsExistByIdAsync(Guid userId, CancellationToken ct)
        {
            return await _dbContext.Users.AnyAsync(x => x.Id == userId, ct);
        }
    }
}
