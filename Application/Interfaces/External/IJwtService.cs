using Application.DTOs.Internal;

namespace Application.Interfaces.External
{
    public interface IJwtService
    {
        string GenerateToken(JwtUserClaimsDto user);
    }
}
