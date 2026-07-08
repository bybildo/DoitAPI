using Application.Interfaces.Repositories;
using Domain.Entities;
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

        public async Task<Guid> AddAsync(Lesson lesson, CancellationToken ct)
        {
            _dbContext.Add(lesson);
            await _dbContext.SaveChangesAsync(ct);
            return lesson.Id;
        }

        public async Task<List<Lesson>> GetListByUserIdAsync(Guid userId, int? limit, CancellationToken ct)
        {
            IQueryable<Lesson> query = _dbContext.Lessons
                .Include(x => x.Topic)
                .Include(x => x.Cards)
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.CreatedAt);

            if (limit.HasValue && limit.Value > 0)
                query = query.Take(limit.Value);

            return await query.ToListAsync(ct);
        }

        public async Task<Lesson?> GetByIdAsync(Guid lessonId, CancellationToken ct)
        {
            return await _dbContext.Lessons
                .Include(x => x.User)
                .Include(x => x.Topic)
                .Include(x => x.Cards)
                    .ThenInclude(x => x.Term)
                .Include(x => x.Cards)
                    .ThenInclude(x => x.Definition)
                .FirstOrDefaultAsync(x => x.Id == lessonId, ct);
        }

        public async Task<Lesson?> GetByIdAsyncWithCards(Guid lessonId, CancellationToken ct)
        {
            return await _dbContext.Lessons
                .Include(x => x.Cards)
                    .ThenInclude(x => x.Term)
                .Include(x => x.Cards)
                    .ThenInclude(x => x.Definition)
                .FirstOrDefaultAsync(x => x.Id == lessonId, ct);
        }
    }
}
