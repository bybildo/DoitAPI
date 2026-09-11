using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Cards.Request
{
    public record GetFsrsCardsRequest
    {
        [Required]
        public Guid lessonId { get; init; }
        public bool isQuotaIgnored { get; init; } = false;
    }
}
