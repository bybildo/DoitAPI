using Application.DTOs.Lessons.Requests;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface ILessonRepository
    {
        Task<Guid> AddAsync(Lesson lesson);
        Task<List<Lesson>> GetListByUserIdAsync(Guid userId, int? limit);
    }
}
