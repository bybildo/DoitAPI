using Application.DTOs.Internal;
using Application.Interfaces.External;
using Application.Interfaces.Internal;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;

namespace Application.Services
{
    public class UserAuthService : IUserAuthService
    {
        private readonly IGoogleAuthService _googleAuthService;
        private readonly IJwtService _jwtService;
        private readonly IUserAuthRepository _userRepository;
        private readonly IUsernameGenerator _usernameGenerator;
        private readonly IUnitOfWork _unitOfWork;

        public UserAuthService(IGoogleAuthService googleAuthService, IJwtService jwtService, IUserAuthRepository userRepository, IUnitOfWork unitOfWork, IUsernameGenerator usernameGenerator)
        {
            _googleAuthService = googleAuthService;
            _jwtService = jwtService;
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _usernameGenerator = usernameGenerator;
        }

        public async Task<string> LoginOrCreateUserAsync(string googleToken, CancellationToken ct)
        {
            var googleUser = await _googleAuthService.GetGoogleUserInfoAsync(googleToken, ct);

            var userExists = await _userRepository.GetByEmailAsync(googleUser.Email, ct);

            if (userExists != null)
            {
                return _jwtService.GenerateToken(new JwtUserClaimsDto(userExists.PublicId, userExists.Name, userExists.PictureUrl));
            }

            var username = await _usernameGenerator.GenerateRandomAsync(ct);

            var user = new User(googleUser.Email, username, googleUser.Name, googleUser.PictureUrl);
            await _userRepository.AddAsync(user, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            var token = _jwtService.GenerateToken(new JwtUserClaimsDto(user.PublicId, user.Name, user.PictureUrl));
            return token;
        }
    }
}
