using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Lessons.Responses
{
    public class TitleGuidResponse
    {
        [Required]
        public string Title { get; set; }
        [Required]
        public Guid Guid { get; set; }
    }
}
