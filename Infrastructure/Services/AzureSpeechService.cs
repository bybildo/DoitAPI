using Application.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using System.Collections.Concurrent;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;

namespace Infrastructure.Services
{
    public class AzureSpeechService : ISpeechService
    {
        private readonly HttpClient _httpClient;
        private readonly string _endpoint;
        private readonly string _apiKey;
        private readonly string _outputFormat;

        public AzureSpeechService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _endpoint = configuration["SpeechSettings:Endpoint"]
                ?? throw new ArgumentNullException("SpeechSettings:Endpoint is missing");

            _apiKey = configuration["SpeechSettings:ApiKey"]
                ?? throw new ArgumentNullException("SpeechSettings:ApiKey is missing");

            _outputFormat = configuration["SpeechSettings:OutputFormat"]
                ?? "audio-16khz-128kbitrate-mono-mp3";

        }

        public async Task<byte[]> GenerateAudioAsync(string text, string languageCode, string voiceName, CancellationToken ct = default)
        {
            string cleanText = CleanTextForSpeech(text);
            if (string.IsNullOrWhiteSpace(cleanText))
                return Array.Empty<byte>();

            string safeText = SecurityElement.Escape(cleanText);

            string ssml = $@"
                <speak version='1.0' xml:lang='{languageCode}'>
                    <voice xml:lang='{languageCode}' name='{voiceName}'>
                        {safeText}
                    </voice>
                </speak>";

            using var request = new HttpRequestMessage(HttpMethod.Post, _endpoint);

            request.Headers.Add("Ocp-Apim-Subscription-Key", _apiKey);
            request.Headers.Add("X-Microsoft-OutputFormat", _outputFormat);
            request.Headers.Add("User-Agent", "DoitApp");

            request.Content = new StringContent(ssml, Encoding.UTF8, "application/ssml+xml");

            var response = await _httpClient.SendAsync(request, ct);

            if (!response.IsSuccessStatusCode)
            {
                string error = await response.Content.ReadAsStringAsync(ct);
                throw new Exception($"Azure TTS Error ({response.StatusCode}): {error}");
            }

            return await response.Content.ReadAsByteArrayAsync(ct);
        }

        public async Task<Dictionary<string, byte[]>> GenerateAudioForWordsAsync(IEnumerable<string> words, string languageCode, string voiceName, CancellationToken ct = default)
        {
            var concurrentResult = new ConcurrentDictionary<string, byte[]>();

            var uniqueWords = words.Where(w => !string.IsNullOrWhiteSpace(w)).Distinct().ToList();

            var options = new ParallelOptions
            {
                MaxDegreeOfParallelism = 20,
                CancellationToken = ct
            };

            await Parallel.ForEachAsync(uniqueWords, options, async (word, token) =>
            {
                try
                {
                    var audioBytes = await GenerateAudioAsync(word, languageCode, voiceName, token);
                    concurrentResult.TryAdd(word, audioBytes);
                }
                catch (Exception)
                {
                   Console.WriteLine($"Failed to generate audio for word: {word}");
                }
            });

            return concurrentResult.ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
        }

        private static string CleanTextForSpeech(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            text = Regex.Replace(text, @"```[\s\S]*?```", m => m.Value.Replace("```", " "));
            text = Regex.Replace(text, @"`([^`]+)`", "$1");

            text = Regex.Replace(text, @"\$\$([\s\S]*?)\$\$", "$1");
            text = Regex.Replace(text, @"\$([^$]+)\$", "$1");
            text = Regex.Replace(text, @"[\\{}^]", " ");

            text = Regex.Replace(text, @"(\*\*|__|\*|_|~~)", "");

            text = Regex.Replace(text, @"\s+", " ").Trim();

            return text;
        }
    }
}