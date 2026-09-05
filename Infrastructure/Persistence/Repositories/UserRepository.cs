using Application.Interfaces.Repositories;
using DocumentFormat.OpenXml.InkML;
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

        public async Task<bool> IsUsernameTakenAsync(string username, CancellationToken ct)
        {
            return await _dbContext.Users.AnyAsync(x => EF.Functions.ILike(x.Username, username), ct);
        }

        public async Task<int?> GetFirstAvailableUsernameSuffixAsync(string baseName, CancellationToken ct)
        {
            var usernames = await _dbContext.Users
                .Where(u => u.Username.StartsWith(baseName))
                .Select(u => u.Username)
                .ToListAsync(ct);

            if (usernames.Count == 0)
                return null;

            var usedSuffixes = new HashSet<int>();

            foreach (var username in usernames)
            {
                if (username.Length <= baseName.Length)
                    continue;

                if (int.TryParse(username.AsSpan(baseName.Length),out var suffix))
                    usedSuffixes.Add(suffix);
            }

            var firstAvailable = 0;

            while (usedSuffixes.Contains(firstAvailable))
                firstAvailable++;
            
            return firstAvailable;
        }
    }
}
