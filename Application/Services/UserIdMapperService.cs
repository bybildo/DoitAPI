using Application.Interfaces.Repositories;
using Application.Interfaces.Services;

namespace Application.Services
{
    public class UserIdMapperService : IUserIdMapperService
    {
        private readonly IUserRepository _userRepository;

        public UserIdMapperService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<long?> GetInternalUserIdAsync(Guid? userId, CancellationToken cancellationToken)
        {
            if (userId == null || userId == Guid.Empty) return null;

            var user = await _userRepository.GetByPublicIdAsync(userId.Value, cancellationToken);

            if (user == null) return null;

            return user.Id;
        }
    }
}
