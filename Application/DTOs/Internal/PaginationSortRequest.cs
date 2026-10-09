using Domain.Enums;

namespace Application.DTOs.Internal
{
    public record PaginationSortRequest : PaginationRequest
    {
        public LessonSortType SortType { get; set; } = LessonSortType.Popular;
    }
}
