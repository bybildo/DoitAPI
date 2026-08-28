using Domain.Constants;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.User.Request
{
    public record UpdateUsernameRequest
    {
        [Required, MinLength(UserConstants.MIN_USERNAME_LENGTH), MaxLength(UserConstants.MAX_USERNAME_LENGTH)]
        public string Username { get; set; }
    }
}
