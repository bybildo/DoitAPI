using Application.DTOs.Internal;
using Application.Interfaces.External;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
    using Domain.Entities;

    namespace Application.Services
    {
        public class UserAuthService : IUserAuthService
        {
            private readonly IGoogleAuthService _googleAuthService;
            private readonly IJwtService _jwtService;
            private readonly IUserRepository _userRepository;

            public UserAuthService(IGoogleAuthService googleAuthService, IJwtService jwtService, IUserRepository userRepository)
            {
                _googleAuthService = googleAuthService;
                _jwtService = jwtService;
                _userRepository = userRepository;
            }

            public async Task<string> LoginOrCreateUserAsync(string googleToken, CancellationToken ct)
            {
                var googleUser = await _googleAuthService.GetGoogleUserInfoAsync(googleToken, ct);

                var userExists = await _userRepository.GetByEmailAsync(googleUser.Email, ct);

                if (userExists != null)
                {
                    return _jwtService.GenerateToken(new JwtUserClaimsDto(userExists.Id, userExists.Name, userExists.PictureUrl));
                }

                var user = new User(googleUser.Email, googleUser.Name, googleUser.PictureUrl);
                await _userRepository.AddAsync(user, ct);

                var token = _jwtService.GenerateToken(new JwtUserClaimsDto(user.Id, user.Name, user.PictureUrl));
                return token;
            }
        }
    }
