using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Users.Responses
{
    public record ShortUserInfoResponse
    {
        [Required]
        public string Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string PictureUrl { get; set; }
        public string Username { get; set; }
    }
}
