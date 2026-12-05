using Application.DTOs.Search.Requests;

namespace Application.DTOs.Collection.Request
{
    public record SearchWithLessonOrCollectionRequest : SearchRequest
    {
        public Guid? LessonOrCollectionId { get; set; }
        public Guid? SubscribeCollectionId { get; set; }
        public Guid? MoveCollectionId { get; set; }
    }
}
