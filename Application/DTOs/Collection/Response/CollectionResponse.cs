using Application.DTOs.Internal;
using Application.DTOs.Lessons.Responses;
using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Collection.Response
{
    public record CollectionResponse
    {
        [Required]
        required public Guid Id { get; init; }
        [Required]
        required public string Title { get; init; }
        required public string? Description { get; init; }
        [Required]
        required public FsrsProgressPercentDto FsrsProgressPercent { get; init; }
        [Required]
        required public int LessonCount {  get; init; }
        [Required]
        required public int CollectionCount { get; init; }
        [Required]
        required public int CardCount { get; init; }

        [Required]
        required public PrivacyType PrivacyType { get; init; }
        [Required]
        required public bool IsFavorite { get; init; }

        [Required]
        required public Guid? AuthorId { get; init; }
        [Required] 
        required public string AuthorName { get; init; }
        [Required] 
        required public string AuthorUrl { get; init; }
        [Required]
        required public bool IsAuthor { get; init; }

        [Required]
        required public DateTime CreatedAt { get; init; }

        [Required]
        required public DateTime UpdatedAt { get; init; }
        required public DateTime? LastOpenedAt { get; init; }

        [Required] public required List<TeachingMethodsType> TeachingMethods { get; init; }
        required public TitleGuidResponse? TitleGuidResponse { get; init; }

        required public string ImageUrl { get; init; }
        required public Guid? ParentCollectionId { get; init; }
        required public List<ShortCollectionResponse> Child { get; init; }
        required public List<LessonsShortListResponse> Lessons { get; init; }

        public DateTime? FsrsRecommendedTime { get; init; }
    }
}