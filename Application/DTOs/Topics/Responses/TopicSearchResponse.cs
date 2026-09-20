using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Topics.Responses
{
    public record TopicSearchResponse
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public string Text { get; set; }
        [Required]
        public int UsesTotal { get; set; }
    }
}
