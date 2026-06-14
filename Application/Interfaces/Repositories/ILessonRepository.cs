using Application.DTOs.Lessons.Requests;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface ILessonRepository
    {
        Task AddLessonAsync(AddLessonRequest);
        Task<List<Lesson>> GetLesson    sAsync();
    }
}
