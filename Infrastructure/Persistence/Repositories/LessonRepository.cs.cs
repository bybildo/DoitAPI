using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Infrastructure.Persistence.Repositories
{
    public class LessonRepository : ILessonRepository
    {
        public Task<Guid> AddAsync(Lesson lesson)
        {
            throw new NotImplementedException();
        }

        public Task<List<Lesson>> GetAsync()
        {
            throw new NotImplementedException();
        }
    }
}
