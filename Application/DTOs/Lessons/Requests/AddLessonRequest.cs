namespace Application.DTOs.Lessons.Requests
{
    public record AddLessonRequest : BaseLessonRequest
    {
        public Guid? FromDraftId { get; init; }
    }
}
