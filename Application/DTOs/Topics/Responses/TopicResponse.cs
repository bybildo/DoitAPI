using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Topics.Responses
{
    public record TopicResponse
    {
        [Required]
        public string Text { get; set; }
    }
}
