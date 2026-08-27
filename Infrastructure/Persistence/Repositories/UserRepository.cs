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

        public async Task<User?> GetByIdAsync(long id, CancellationToken ct)
        {
            return await _dbContext.Users.FirstOrDefaultAsync(x => x.Id == id, ct);
        }

        public async Task<User?> GetByPublicIdAsync(Guid publicUserId, CancellationToken ct)
        {
            return await _dbContext.Users.Where(x => x.PublicId == publicUserId).FirstOrDefaultAsync(ct);
        }
    }
}
