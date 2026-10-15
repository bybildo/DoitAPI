using Application.DTOs.Search.Requests;

namespace Application.DTOs.Collection.Request
{
    public record SearchWithLessonOrCollectionRequest : SearchRequest
    {
        public Guid? LessonOrCollectionId { get; set; }
    }
}
