using Application.DTOs.Internal;

namespace Application.Interfaces.External
{
    public interface IGoogleAuthService
    {
        Task<GoogleUserInfoDTO> GetGoogleUserInfoAsync(string googleToken, CancellationToken ct);
    }
}
