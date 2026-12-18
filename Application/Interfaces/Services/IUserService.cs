using Application.DTOs.Internal;
using Application.DTOs.Search.Requests;
using Application.DTOs.User.Request;
using Application.DTOs.User.Response;
using Application.DTOs.Users.Responses;

namespace Application.Interfaces.Services
{
    public interface IUserService
    {
        Task<MyUserInfoResponse> GetMyUserInfoAsync(long userId, CancellationToken cancellationToken);
        Task<EntryUserInfoResponse> GetUserEntryInfoAsync(long userId, CancellationToken cancellationToken);
        Task<List<ShortUserInfoResponse>> GetUsersBySearchRequestAsync(long userId, SearchRequest request, CancellationToken cancellationToken);
        Task UpdateNameAsync(long userId, UpdateNameRequest request, CancellationToken cancellationToken);
        Task UpdateUsernameAsync(long userId, UpdateUsernameRequest request, CancellationToken cancellationToken);
        Task<bool> IsUsernameValidAsync(string username, CancellationToken cancellationToken);
        Task UpdateImageAsync(long userId, string imageUrl, CancellationToken cancellationToken);
        Task<ProfileUserInfoResponse> GetProfileUserInfoAsync(Guid publicUserId, CancellationToken cancellationToken);
        Task<long> CreateUser(CreateUserRequest request, CancellationToken ct);
        Task UpdateUserSettingAsync(long userId, UpdateUserSettingsRequest request, CancellationToken ct);
        Task<UserSettingsResponse> GetUserSettingAsync(long userId, CancellationToken ct);
        Task<FlameToolbarResponse> GetToolbarStreakResponse(long userId, CancellationToken ct);
        Task<FlameProfileResponse> GetProfileStreakResponse(long userId, Guid? targetId, CancellationToken ct);
        Task<List<CalendarFlameStatusResponse>> GetProfileCalendarStreakResponse(long userId, DateOnly date, CancellationToken ct);
    }
}
