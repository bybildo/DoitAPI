using Application.DTOs.Internal;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Lessons.Responses
{
    public record LessonsShortListResponse
    {
        [Required] public Guid Id { get; init; }
        [Required] public string Title { get; init; }
        [Required] public string? ImageUrl { get; init; }
        [Required] public string Topic { get; init; }
        [Required] public int CardsCount { get; init; }
        [Required] public DateTime UpdatedAt { get; init; }
        public DateTime? OpenedAt { get; init; }
        [Required] public int FsrsDueCount { get; init; }
        [Required] public int FsrsNewCount { get; init; }
        [Required] public bool IsHavePictures { get; init; }
        public FsrsProgressPercentDto? FsrsProgressPercent { get; init; }
        public DeadlineProgressPercentDto? DeadlineProgressPercent { get; init; }
        public DateOnly? DeadlineDate { get; init; }
    }
}
