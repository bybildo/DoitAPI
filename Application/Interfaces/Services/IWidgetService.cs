using Application.DTOs.Widgets.Requests;
using Application.DTOs.Widgets.Responses;
using Domain.Entities;

namespace Application.Interfaces.Services
{
    public interface IWidgetService
    {
        Task<List<CreateDailyWordRequest>> GenerateDailyWordsBatchAsync(int count = 7, string targetLanguageCode = "en", CancellationToken ct = default);
        Task<DailyWordResponse?> GetDailyWordAsync(string languageCode = "uk", DateOnly? date = null, CancellationToken ct = default);
        Task<int> AddDailyWordAsync(CreateDailyWordRequest request, CancellationToken ct);
        Task AddDailyWordsRangeAsync(IEnumerable<CreateDailyWordRequest> requests, CancellationToken ct);

        Task AddDailyPollAsync(CreateDailyPollRequest request, CancellationToken ct);
        Task AddDailyPollsRangeAsync(IEnumerable<CreateDailyPollRequest> requests, CancellationToken ct);
        Task<DailyPollResponse?> GetDailyPollAsync(long? userId, string languageCode, DateOnly? date, CancellationToken ct);
        Task<DailyPollResponse> VoteDailyPollAsync(long userId, int optionOrder, string languageCode, CancellationToken ct);
    }
}
