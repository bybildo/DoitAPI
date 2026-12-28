using Application.DTOs.Search.Requests;
using Domain.Entities;
using Domain.Enums;

namespace Application.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(long id, CancellationToken ct);
        Task<long?> GetIdByPublicIdAsync(Guid id, CancellationToken ct);
        Task<(User? User, int UnreadCount)> GetByIdWithSettingsAndActivityAndMessageCountAsync(long id, DateOnly today, CancellationToken ct);
        Task<User?> GetByPublicIdAsync(Guid publicUserId, CancellationToken ct);
        Task<List<User>> GetByIdsAsync(List<long> ids, CancellationToken ct);
        Task<List<long>> GetIdsByPublicIdsAsync(List<Guid> publicIds, CancellationToken ct);
        Task<int?> GetFirstAvailableUsernameSuffixAsync(string baseName, CancellationToken ct);
        Task<bool> IsUsernameTakenAsync(string username, CancellationToken ct);
        Task<List<User>> GetBySearchRequestAsync(long userId, SearchRequest request, CancellationToken ct);
        Task<List<long>> GetIdsByUsernamesAsync(List<string> usernames, CancellationToken ct);
        Task<UserSettings?> GetUserSettingsAsync(long userId, CancellationToken ct);
        Task<(UserSettings? Settings, UserActivity? Activity)> GetUserSettingsAndDailyActivityAsync(long userId, DateOnly date, CancellationToken ct);
        Task AddUserActivityAsync(UserActivity activity, CancellationToken ct);
        Task AddUserSettingsAsync(UserSettings userSettings, CancellationToken ct);
        Task AddUserActivitiesAsync(List<UserActivity> activities, CancellationToken ct);
        Task<(UserSettings? Settings, List<UserActivity> Activities)> GetSettingsAndActivitiesRangeAsync(long userId, DateOnly from, DateOnly to, CancellationToken ct);
        Task<Dictionary<FlameStatus, int>> GetFlameCountsInRangeAsync(long userId, DateOnly from, DateOnly to, CancellationToken ct);
        Task<Dictionary<DateOnly, FlameStatus>> GetFlameStatusesByDateRangeAsync(long userId, DateOnly from, DateOnly to, CancellationToken ct);
        Task<int> GetConsecutiveMaxFlameDaysBeforeTodayAsync(long userId, DateOnly today, CancellationToken ct);
    }
}
