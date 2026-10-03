using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Lessons.Responses
{
    public record UsersAcessesResponse
    {
        [Required]
        public string UserId { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Username { get; set; }
        [Required]
        public string PictureUrl { get; set; }
        public DateTime? AddedAt { get; set; }
    }
}
