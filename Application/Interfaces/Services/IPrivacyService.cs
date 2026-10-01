using Domain.Entities;

namespace Application.Interfaces.Services
{
    public interface IPrivacyService
    {
        bool HasAccess(long userId, Lesson lesson);
        Task<List<long>> GetExistingAccessUserIdsAsync(long lessonId, CancellationToken ct);
        Task AddUserAccessAsync(UserLessonAccess userLessonAccess, CancellationToken ct, bool saveChanges = true);
        Task AddUsersAccessAsync(List<UserLessonAccess> userLessonAccesses, CancellationToken ct, bool saveChanges = true);
        Task DeleteUserAccessAsync(List<UserLessonAccess> userLessonAccess, CancellationToken ct, bool saveChanges = true);
        Task ClearLessonAccessAsync(long lessonId, CancellationToken ct, bool saveChanges = true);
    }
}
