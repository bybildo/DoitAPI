using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.User.Response
{
    public record ProfileUserInfoResponse
    {
        [Required]
        required public Guid Id { get; set; }

        [Required]
        required public string Name { get; set; }

        [Required]
        required public string Username { get; set; }

        [Required]
        required public string ImageUrl { get; set; }
    }
}
