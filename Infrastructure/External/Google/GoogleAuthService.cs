using Application.DTOs.Internal;
using Application.Interfaces.External;
using Domain.Exceptions;

namespace DoitAPI.Infrastructure.External.Google
{
    public class GoogleAuthService : IGoogleAuthService
    {
        public async Task<GoogleUserInfoDTO> GetGoogleUserInfoAsync(string accessToken, CancellationToken ct)
        {
            using var httpClient = new HttpClient();

            var request = new HttpRequestMessage(HttpMethod.Get, "https://www.googleapis.com/oauth2/v3/userinfo");
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

            var response = await httpClient.SendAsync(request, ct);

            if (!response.IsSuccessStatusCode)
                throw new GoogleAuthenticationException("Error while verifying Google token");

            var content = await response.Content.ReadAsStringAsync(ct);
            var userInfo = System.Text.Json.JsonSerializer.Deserialize<GoogleUserInfoDTO>(content, new System.Text.Json.JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return userInfo!;
        }
    }
}
