using Domain.Enums;
using System.ComponentModel.DataAnnotations;


namespace Application.DTOs.Cards.Responses
{
    public record CardFsrsTeachingResponse
    {
        [Required] public required CardResponse Card { get; set; }
        [Required] public required TeachingMethodsType TeachingMethod { get; set; }
        [Required] public required CardProgressStatusType Status { get; set; }
    }
}
