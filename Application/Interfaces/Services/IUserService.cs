using Application.DTOs.Users.Responses;

namespace Application.Interfaces.Services
{
    public interface IUserService
    {
        Task<UserInfoResponse> GetUserInfoAsync(long userId, CancellationToken cancellationToken);
    }
}
