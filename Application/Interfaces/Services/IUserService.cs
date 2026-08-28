using Application.DTOs.User.Request;
using Application.DTOs.Users.Responses;

namespace Application.Interfaces.Services
{
    public interface IUserService
    {
        Task<UserInfoResponse> GetUserInfoAsync(long userId, CancellationToken cancellationToken);
        Task<ShortUserInfoResponse> GetShortUserInfoAsync(long userId, CancellationToken cancellationToken);
        Task UpdateNameAsync(long userId, UpdateNameRequest request, CancellationToken cancellationToken);
        Task UpdateUsernameAsync(long userId, UpdateUsernameRequest request, CancellationToken cancellationToken);
        Task<bool> IsUsernameValidAsync(string username, CancellationToken cancellationToken);
        Task UpdateImageAsync(long userId, string imageUrl, CancellationToken cancellationToken);
    }
}
