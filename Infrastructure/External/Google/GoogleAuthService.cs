using Application.DTOs.Internal;
using Application.Interfaces.External;
using Domain.Exceptions;
using Google.Apis.Auth;
using Microsoft.Extensions.Configuration;

namespace DoitAPI.Infrastructure.External.Google
{
    public class GoogleAuthService : IGoogleAuthService
    {
        private readonly string _clientId;

        public GoogleAuthService(IConfiguration configuration)
        {
            _clientId = configuration["GoogleAuth:ClientId"]
                ?? throw new InternalServerException("Google ClientId is missing in appsettings");
        }

        public async Task<GoogleUserInfoDTO> GetGoogleUserInfoAsync(string idToken, CancellationToken ct)
        {
            try
            {
                var settings = new GoogleJsonWebSignature.ValidationSettings()
                {
                     Audience = new[] { _clientId }
                };

                var payload = await GoogleJsonWebSignature.ValidateAsync(idToken, settings);

                return new GoogleUserInfoDTO
                {
                    Email = payload.Email,
                    Name = payload.Name,
                    PictureUrl = payload.Picture
                };
            }
            catch (InvalidJwtException ex)
            {
                throw new GoogleAuthenticationException("Invalid Google ID token." + ex.Message);
            }
        }}
}
