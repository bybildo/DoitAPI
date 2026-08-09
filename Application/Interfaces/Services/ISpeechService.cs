namespace Application.Interfaces.Services
{
    public interface ISpeechService
    {
        Task<byte[]> GenerateAudioAsync(string text, string languageCode, string voiceName, CancellationToken ct = default);
        Task<Dictionary<string, byte[]>> GenerateAudioForWordsAsync(IEnumerable<string> words, string languageCode, string voiceName, CancellationToken ct = default);
    }
}
