using Application.DTOs.Cards.Responses;

namespace Application.DTOs.AI
{
    public record AiGeneratedLessonResponse(
        List<CardResponse> Cards,
        string? CreationToken
    );
}
