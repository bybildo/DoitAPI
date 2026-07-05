using Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.Eventing.Reader;
using System.Security.Claims;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BaseController : ControllerBase
    {
        protected Guid GetUserId(bool allowAnonymous = false)
        {
            var stringUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(stringUserId))
            {
                if (allowAnonymous) 
                    return Guid.Empty;
                else 
                    throw new InternalServerException("JWT token error: The token does not contain a user ID");
            }

            if (!Guid.TryParse(stringUserId, out Guid guidUserId))
                throw new InternalServerException("JWT token error: The token does not contain a valid user ID");

            return guidUserId;
        }
    }
}
