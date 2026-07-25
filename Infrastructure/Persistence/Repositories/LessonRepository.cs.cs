using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class LessonRepository : ILessonRepository
    {
        private readonly AppDbContext _dbContext;

        public LessonRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddAsync(Lesson lesson, CancellationToken ct)
        {
            _dbContext.Add(lesson);
        }

        public async Task<List<Lesson>> GetListByUserIdAsync(Guid userId, int? limit, CancellationToken ct)
        {
            IQueryable<Lesson> query = _dbContext.Lessons
                .Include(x => x.Topic)
                .Include(x => x.Cards)
                .Include(x => x.UserLessonSettings.Where(s => s.UserId == userId))
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.CreatedAt);

            if (limit.HasValue && limit.Value > 0)
                query = query.Take(limit.Value);

            return await query.ToListAsync(ct);
        }

        public async Task<Lesson?> GetByIdAsync(Guid currentUserId, Guid lessonId, CancellationToken ct)
        {
            return await _dbContext.Lessons
                .Include(x => x.User)
                .Include(x => x.Topic)
                .Include(x => x.Cards).ThenInclude(x => x.Term)
                .Include(x => x.Cards).ThenInclude(x => x.Definition)
                .Include(x => x.LessonTags).ThenInclude(x => x.Tag)
                .Include(x => x.UserLessonSettings.Where(s => s.UserId == currentUserId))
                .FirstOrDefaultAsync(x => x.Id == lessonId, ct);
        }

        public async Task<Lesson?> GetByIdAsyncWithCards(Guid lessonId, CancellationToken ct)
        {
            return await _dbContext.Lessons
                .Include(x => x.Cards).ThenInclude(x => x.Term)
                .Include(x => x.Cards).ThenInclude(x => x.Definition)
                .FirstOrDefaultAsync(x => x.Id == lessonId, ct);
        }

        public async Task AddOrUpdateMemorizationAsync(UserLessonSettings userLessonSettings, CancellationToken ct)
        {
            var existing = await _dbContext.UserLessonSettings
                .FirstOrDefaultAsync(x => x.UserId == userLessonSettings.UserId && x.LessonId == userLessonSettings.LessonId, ct);

            if (existing == null)
                _dbContext.UserLessonSettings.Add(userLessonSettings);
            else
                existing.MemorizationType = userLessonSettings.MemorizationType;
        }

        public async Task RemoveMemorizationAsync(UserLessonSettings userLessonSettings, CancellationToken ct)
        {
            _dbContext.UserLessonSettings.Remove(userLessonSettings);
        }
    }
}
