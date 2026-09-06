using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Lessons.Requests
{
    public record GetUserShortListRequest
    {
        [Required]
        public Guid UserId { get; set; }

        public LessonSortType SortType { get; set; } = LessonSortType.Newest;
        public int Limit { get; set; } = 0;
    }
}
