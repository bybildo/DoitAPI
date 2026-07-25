using Application.DTOs.Lessons.Requests;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface ILessonRepository
    {
        Task AddAsync(Lesson lesson, CancellationToken ct);
        Task<List<Lesson>> GetListByUserIdAsync(Guid userId, int? limit, CancellationToken ct);
        Task<Lesson?> GetByIdAsync(Guid currentUserId, Guid lessonId, CancellationToken ct);
        Task<Lesson?> GetByIdAsyncWithCards(Guid lessonId, CancellationToken ct);
        Task AddOrUpdateMemorizationAsync(UserLessonSettings userLessonSettings, CancellationToken ct);
        Task RemoveMemorizationAsync(UserLessonSettings userLessonSettings, CancellationToken ct);
    }
}
