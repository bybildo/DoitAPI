using Application.DTOs.Internal;
using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Search.Requests
{
    public record SearchRequest : PaginationRequest
    {
        [Required]
        public string Text { get; set; }
        public bool InteractedOnly { get; set; } = false;
        public LessonSortType SortType { get; set; } = LessonSortType.Popular;
    }
}
