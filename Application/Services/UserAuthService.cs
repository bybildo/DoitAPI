using Application.DTOs.Internal;
using Application.Interfaces.External;
using Application.Interfaces.Internal;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Utils;
using Domain.Constants;
using Domain.Entities;

namespace Application.Services
{
    public class UserAuthService : IUserAuthService
    {
        private readonly IGoogleAuthService _googleAuthService;
        private readonly IJwtService _jwtService;
        private readonly IUserAuthRepository _userAuthRepository;
        private readonly IUsernameGenerator _usernameGenerator;
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UserAuthService(IGoogleAuthService googleAuthService, IJwtService jwtService, IUserAuthRepository userAuthRepository, IUnitOfWork unitOfWork, IUsernameGenerator usernameGenerator, IUserRepository userRepository)
        {
            _googleAuthService = googleAuthService;
            _jwtService = jwtService;
            _userAuthRepository = userAuthRepository;
            _unitOfWork = unitOfWork;
            _usernameGenerator = usernameGenerator;
            _userRepository = userRepository;
        }

        public async Task<string> LoginOrCreateUserAsync(string googleToken, CancellationToken ct)
        {
            var googleUser = await _googleAuthService.GetGoogleUserInfoAsync(googleToken, ct);

            var userExists = await _userAuthRepository.GetByEmailAsync(googleUser.Email, ct);

            if (userExists != null)
                return _jwtService.GenerateToken(new JwtUserClaimsDto(userExists.PublicId));

            var name = StringUtils.GetNormalizedName(googleUser.Name);
            var username = await _usernameGenerator.GenerateRandomAsync(ct);

            var user = new User(googleUser.Email, username, name, googleUser.PictureUrl);
            await _userAuthRepository.AddAsync(user, ct);

            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var initialActivity = new UserActivity(user, today)
            {
                EnergyGoal = FsrsConstants.DefaultDailyEnergy
            };
            await _userRepository.AddUserActivityAsync(initialActivity, ct);

            await _unitOfWork.SaveChangesAsync(ct);

            return _jwtService.GenerateToken(new JwtUserClaimsDto(user.PublicId));
        }

        public async Task<string> UpdateEmailAsync(long userId, string googleToken, CancellationToken ct)
        {
            var user = await _userRepository.GetByIdAsync(userId, ct);

            if (user == null)
                throw new Exception(DomainErrors.UserDoesNotExist);

            var googleUser = await _googleAuthService.GetGoogleUserInfoAsync(googleToken, ct);

            var userExists = await _userAuthRepository.GetByEmailAsync(googleUser.Email, ct);
            if (userExists != null)
                throw new Exception(DomainErrors.UserAlreadyExists);

            user.Email = googleUser.Email;
            await _unitOfWork.SaveChangesAsync(ct);

            return _jwtService.GenerateToken(new JwtUserClaimsDto(user.PublicId));
        }
    }
}
