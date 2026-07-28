using Application.DTOs.Cards.Responses;
using Application.DTOs.External;

namespace Application.Interfaces.Services
{
    public interface IAiLessonGeneratorService
    {
        Task<List<CardResponse>> GenerateCardsAsync(AiLessonGeneratorRequest request, CancellationToken cancellationToken = default);
    }
}
