using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Users.Requests
{
    public record GoogleTokenRequest
    {
        [Required]
        public string GoogleToken { get; set; }
    }
}
