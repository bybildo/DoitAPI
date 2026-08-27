using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Users.Responses
{
    public record UserInfoResponse
    {
        [Required]
        required public string Name { get; set; }

        [Required]
        required public string Username { get; set; }

        [Required]
        required public string Email { get; set; }

        [Required]
        required public string ImageUrl { get; set; }
    }
}
