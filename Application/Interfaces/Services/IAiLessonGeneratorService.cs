using Application.DTOs.Cards.Responses;

namespace Application.Interfaces.Services
{
    public interface IAiLessonGeneratorService
    {
        Task<List<CardResponse>> GenerateCardsAsync(string topic, string text, int cardsCount, CancellationToken cancellationToken = default);
    }
}
