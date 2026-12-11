using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace WebApi.DTOs
{
    public class UploadCardsAudioUpdate
    {
        [Required]
        public Guid LessonId { get; init; }

        [Required]
        public List<int> Indexes { get; init; } = new List<int>();

        [Required]
        public List<CardSideType> Sides { get; init; } = new List<CardSideType>();

        [Required]
        public List<IFormFile> Files { get; init; } = new List<IFormFile>();
    }
}
