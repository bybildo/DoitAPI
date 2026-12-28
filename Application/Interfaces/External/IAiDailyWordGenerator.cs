using Application.DTOs.Widgets.Requests;

namespace Application.Interfaces.External
{
    public interface IAiDailyWordGenerator
    {
        Task<List<CreateDailyWordRequest>> GenerateDailyWordsAsync(int count, IEnumerable<string> supportedLanguages, IEnumerable<string> excludeWords, CancellationToken ct);
    }
}
