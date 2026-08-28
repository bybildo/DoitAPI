using Domain.Constants;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.User.Request
{
    public record UpdateNameRequest
    {
        [Required, MinLength(UserConstants.MIN_NAME_LENGTH), MaxLength(UserConstants.MAX_NAME_LENGTH)]
        public string Name { get; set; }
    }
}
