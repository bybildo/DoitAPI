using Application.DTOs.Lessons.Responses;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Collection.Response
{
    public record CollectionResponse
    {
        [Required]
        public Guid Id { get; init; }
        [Required]
        public string Title { get; init; }
        public string? Description { get; init; }
        [Required]
        public int Progress { get; init; } 

        public Guid? ParentCollectionId { get; init; }
        public List<CollectionResponse> ChildCollections { get; init; }
        public List<LessonsShortListResponse> Lessons { get; init; }
    }
}
