using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class UserAuthRepository : IUserAuthRepository
    {
        private readonly AppDbContext _dbContext;

        public UserAuthRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddAsync(User user, CancellationToken ct)
        {
            _dbContext.Users.Add(user);
        }

        public async Task<User?> GetByEmailAsync(string email, CancellationToken ct)
        {
            return await _dbContext.Users.FirstOrDefaultAsync(x => x.Email == email, ct);
        }
    }
}
