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

        public async Task<Guid> AddAsync(Lesson lesson)
        {
            _dbContext.Add(lesson);
            await _dbContext.SaveChangesAsync();
            return lesson.Id;
        }

        public async Task<List<Lesson>> GetListByUserIdAsync(Guid userId)
        {
            return await _dbContext.Lessons
                .Include(x => x.Topic)
                .Include(x => x.Cards)
                .Where(x => x.UserId == userId)
                .ToListAsync();
        }
    }
}
