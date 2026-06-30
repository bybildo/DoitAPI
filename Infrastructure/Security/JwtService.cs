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
            dotnet user-secrets set "Jwt:Secret" "будь-який_ваш_довгий_секретний_ключ_мінімум_16_символів"
            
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
                // Саме цей клейм ASP.NET шукатиме для User.GetUserId()
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                
                // Коли з'явиться роль додати це:
                //new Claim(ClaimTypes.Role, user.Role),
                new Claim(JwtRegisteredClaimNames.Name, user.Name ?? ""),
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
    }
}
