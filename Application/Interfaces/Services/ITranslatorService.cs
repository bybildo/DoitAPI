using Application.DTOs.External.Translator;

namespace Application.Interfaces.Services
{
    public interface ITranslatorService
    {
        Task<string> TranslatePhraseAsync(TranslatePhraseRequest request, CancellationToken ct);
        Task<List<string>> TranslatePhrasesAsync(TranslatePhrasesListRequest request, CancellationToken ct);
    }
}
