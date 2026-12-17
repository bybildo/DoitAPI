using Application.DTOs.Search.Requests;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(long id, CancellationToken ct);
        Task<User?> GetByIdWithSettingsAndActivityAsync(long id, DateOnly date, CancellationToken ct);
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
    }
}
