using Application.Interfaces.Repositories;
using DocumentFormat.OpenXml.Wordprocessing;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class UserLessonAccessRepository : IUserLessonAccessRepository
    {
        public readonly AppDbContext _dbContext;

        public UserLessonAccessRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddAsync(UserLessonAccess userLessonAccess, CancellationToken ct)
        {
            _dbContext.Add(userLessonAccess);
        }

        public async Task AddAsync(List<UserLessonAccess> userLessonAccesses, CancellationToken ct)
        {
            _dbContext.AddRange(userLessonAccesses);
        }

        public async Task<List<long>> GetExistingIdsAsync(long lessonId, CancellationToken ct)
        {
            return await _dbContext.UserLessonAccesses.Where(x => x.LessonId == lessonId).Select(x => x.UserId).ToListAsync();
        }

        public async Task DeleteAsync(List<UserLessonAccess> userLessonAccesses, CancellationToken ct)
        {
            _dbContext.UserLessonAccesses.RemoveRange(userLessonAccesses);
        }

        public async Task DeleteAllByLessonIdAsync(long lessonId, CancellationToken ct)
        {
            _dbContext.UserLessonAccesses.RemoveRange(_dbContext.UserLessonAccesses.Where(x => x.LessonId == lessonId));
        }
    }
}
