using Application.DTOs.Internal;

namespace Application.Interfaces.External
{
    public interface IJwtService
    {
        string GenerateToken(JwtUserClaimsDto user);
        string GenerateLessonGenerationToken(long userId, string source, int expiryMinutes = 15);
        bool TryValidateLessonGenerationToken(string? token, long expectedUserId, string expectedSource);
    }
}
