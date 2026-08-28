using Application.Interfaces.Services;
using Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BaseController : ControllerBase
    {
        private IUserIdMapperService? _userIdMapperService;
        protected IUserIdMapperService UserIdMapper =>
            _userIdMapperService ??= HttpContext.RequestServices.GetRequiredService<IUserIdMapperService>();

        protected async Task<long> GetUserIdAsync(bool allowAnonymous = false, CancellationToken ct = default)
        {
           var guidUserId = GetPublicUserIdAsync(allowAnonymous, ct);

            if (guidUserId == Guid.Empty)
                return -1;

            var userId = await UserIdMapper.GetInternalUserIdAsync(guidUserId, ct);
            if (userId == null)
                throw new UnauthorizedException("JWT token error: The user ID does not exist");

            return userId.Value;
        }

        protected Guid GetPublicUserIdAsync(bool allowAnonymous = false, CancellationToken ct = default)
        {
            var stringUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(stringUserId))
            {
                if (allowAnonymous)
                    return Guid.Empty;
                else
                    throw new UnauthorizedException("JWT token error: The token does not contain a user ID");
            }

            if (!Guid.TryParse(stringUserId, out Guid guidUserId))
                throw new UnauthorizedException("JWT token error: The token does not contain a valid user ID");

            return guidUserId;
        }
    }
}
