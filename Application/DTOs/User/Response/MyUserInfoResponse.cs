using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.User.Response
{
    public record MyUserInfoResponse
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
