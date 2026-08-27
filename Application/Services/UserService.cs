using Application.DTOs.Users.Responses;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;

namespace Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userService)
        {
            _userRepository = userService;
        }

        public async Task<UserInfoResponse> GetUserInfoAsync(long userId, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);

            return new UserInfoResponse()
            {
                Name = user.Name,
                Username = user.Name,
                Email = user.Email,
                ImageUrl = user.PictureUrl
            };
        }
    }
}