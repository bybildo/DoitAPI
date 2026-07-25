using Application.DTOs.Lessons.Requests;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface ILessonRepository
    {
        Task AddAsync(Lesson lesson, CancellationToken ct);
        Task<Lesson?> GetByPublicIdAsync(Guid publicLessonId, CancellationToken ct);
        Task<List<Lesson>> GetListByUserIdAsync(long userId, int? limit, CancellationToken ct);
        Task<Lesson?> GetByPublicIdAsyncWithDetails(long currentUserId, Guid publicLessonId, CancellationToken ct);
        Task<Lesson?> GetByPublicIdAsyncWithCards(Guid publicLessonId, CancellationToken ct);
        Task AddOrUpdateMemorizationAsync(UserLessonSettings userLessonSettings, CancellationToken ct);
        Task RemoveMemorizationAsync(UserLessonSettings userLessonSettings, CancellationToken ct);
    }
}
