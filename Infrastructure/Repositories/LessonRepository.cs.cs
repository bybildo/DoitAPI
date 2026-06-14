using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Infrastructure.Repositories
{
    public class LessonRepository : ILessonRepository
    {
        public Task AddLessonAsync(Lesson lesson)
        {
            throw new NotImplementedException();
        }

        public Task<List<Lesson>> GetLessonsAsync()
        {
            throw new NotImplementedException();
        }
    }
}
