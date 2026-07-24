using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Tag.Responses
{
    public record TagResponse
    {
        [Required]
        public string Text { get; set; }
    }
}
