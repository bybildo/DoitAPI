using Domain.Enums;

namespace Application.DTOs.Internal
{
    public record UpdateCardsAudioDto(int Index, CardSideType Side, Stream Stream);
}
