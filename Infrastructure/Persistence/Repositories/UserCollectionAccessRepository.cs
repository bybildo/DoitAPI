using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class UserCollectionAccessRepository : IUserCollectionAccessRepository
    {
        public readonly AppDbContext _dbContext;

        public UserCollectionAccessRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<long>> GetExistingIdsAsync(long collectionId, CancellationToken ct)
        {
            return await _dbContext.UserCollectionAccesses.Where(x => x.CollectionId == collectionId).Select(x => x.UserId).ToListAsync();
        }

        public async Task AddAsync(List<UserCollectionAccess> userCollectionAccesses, CancellationToken ct)
        {
            _dbContext.AddRange(userCollectionAccesses);
        }

        public async Task DeleteAsync(List<UserCollectionAccess> userCollectionAccesses, CancellationToken ct)
        {
            _dbContext.UserCollectionAccesses.RemoveRange(userCollectionAccesses);
        }
    }
}
