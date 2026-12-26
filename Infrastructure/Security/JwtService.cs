using Domain.Entities;
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Application.Interfaces.External;
using Application.DTOs.Internal;

namespace Infrastructure.Security
{
    public class JwtService : IJwtService
    {   /*
            УВАГА: Ключ "Jwt:Secret" не зберігається в Git задля безпеки.
            Він налаштований локально на моєму пристрої через механізм dotnet user-secrets.
            
            Щоб проєкт успішно запустився у вас, відкрийте термінал у папці WebApi 
            та виконайте наступні команди:
            dotnet user-secrets init (якщо ще не робили цього для цього проєкту)
            dotnet user-secrets set "Jwt:Secret" "будь-який_ваш_довгий_секретний_ключ_мінімум_32_символи"
            
            На продакшені (сервері) цей ключ задається через змінні оточення (Environment Variables) як Jwt__Secret.
        */

        private readonly string _secret;
        private readonly int _expiryDays;

        public JwtService(IConfiguration config)
        {
            _secret = config["Jwt:Secret"] ?? throw new ArgumentNullException("Jwt:Secret is missing. View Infrastructure\\Security\\JwtService");
            _expiryDays = 28;
        }

        public string GenerateToken(JwtUserClaimsDto user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddDays(_expiryDays),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string GenerateLessonGenerationToken(long userId, string source, int expiryMinutes = 15)
        {
            var claims = new List<Claim>
            {
                new Claim("uid", userId.ToString()),
                new Claim("source", source),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public bool TryValidateLessonGenerationToken(string? token, long expectedUserId, string expectedSource)
        {
            if (string.IsNullOrWhiteSpace(token))
                return false;

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_secret);

            try
            {
                var principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(1)
                }, out _);

                var uid = principal.FindFirst("uid")?.Value;
                var source = principal.FindFirst("source")?.Value;

                return uid == expectedUserId.ToString() && source == expectedSource;
            }
            catch
            {
                return false;
            }
        }
    }
}
