using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Internal
{
    public record FsrsProgressPercentDto
    {
        [Required] public int FsrsReview { get; init; }
        [Required] public int FsrsLearning { get; init; }
        [Required] public int FsrsRelearning { get; init; }
    }
}
