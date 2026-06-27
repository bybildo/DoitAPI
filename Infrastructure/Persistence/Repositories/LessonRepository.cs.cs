using Application.Interfaces.Repositories;
using Domain.Entities;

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

        public Task<List<Lesson>> GetAsync()
        {
            throw new NotImplementedException();
        }
    }
}
