using Application.DTOs.Users.Responses;

namespace Application.DTOs.Lessons.Responses
{
    public class PrivacySettingsResponse
    {
        public string? Password { get; set; }
        public List<ShortUserInfoResponse> UserAccess { get; set; } = new();

    }
}
