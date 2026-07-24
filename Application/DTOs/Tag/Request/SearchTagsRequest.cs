using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Tag.Request
{
    public class SearchTagsRequest
    {
        [Required]
        public string Text { get; set; }
        public int Limit { get; set; } = 3;
    }
}
