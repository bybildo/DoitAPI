using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IUserLessonAccessRepository
    {
        Task<List<long>> GetExistingIdsAsync(long lessonId, CancellationToken ct);
        Task AddAsync(UserLessonAccess userLessonAccess, CancellationToken ct);
        Task AddAsync(List<UserLessonAccess> userLessonAccesses, CancellationToken ct);
        Task DeleteAsync(List<UserLessonAccess> userLessonAccesses, CancellationToken ct);
        Task DeleteAllByLessonIdAsync(long lessonId, CancellationToken ct);
    }
}
