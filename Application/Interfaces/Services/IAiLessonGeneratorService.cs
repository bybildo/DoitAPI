using Application.DTOs.AI;
using Application.DTOs.Cards.Responses;

namespace Application.Interfaces.Services
{
    public interface IAiLessonGeneratorService
    {
        Task<List<CardResponse>> GenerateCardsAsync(AiLessonGeneratorRequest request, CancellationToken cancellationToken = default);
    }
}
