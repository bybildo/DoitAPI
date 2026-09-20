using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Tag.Responses
{
    public record TagSearchResponse
    {
        [Required]
        public long Id { get; set; }
        [Required]
        public string Text { get; set; }
        [Required]
        public int UsesTotal { get; set; }
    }
}
