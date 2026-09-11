using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Cards.Responses
{
    public record FsrsSessionResponse
    {
        [Required]
        public required List<CardFsrsTeachingResponse> Queue { get; set; }

        [Required]
        public required List<CardResponse> AllCards { get; set; }
    }
}
