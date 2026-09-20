using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Cards.Responses
{
    public record CardForSearchResponse
    {
        [Required]
        public CardResponse Card { get; init; }

        public bool HasStatistic { get; init; }
        public int Progress { get; init; }
        public DateTime Due { get; init; }  
        public Guid? LessonId { get; init; }
    }
}
