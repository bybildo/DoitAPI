using System.Text;
using System.Text.Json;
using Application.DTOs.External.Translator;
using Application.Interfaces.Services;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Services
{
    public class AzureTranslatorService : ITranslatorService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string _region;

        public AzureTranslatorService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;

            var endpoint = configuration["TranslatorSettings:Endpoint"]
                           ?? "https://api.cognitive.microsofttranslator.com/";

            _httpClient.BaseAddress = new Uri(endpoint);

            _apiKey = configuration["TranslatorSettings:ApiKey"]
                      ?? throw new ArgumentNullException("TranslatorSettings:ApiKey is missing");

            _region = configuration["TranslatorSettings:Region"]
                      ?? throw new ArgumentNullException("TranslatorSettings:Region is missing");
        }

        public async Task<string> TranslatePhraseAsync(TranslatePhraseRequest request, CancellationToken ct)
        {
            var listRequest = new TranslatePhrasesListRequest
            {
                Phrases = new List<string> { request.Phrase },
                FromLanguage = request.FromLanguage,
                ToLanguage = request.ToLanguage
            };

            var results = await TranslatePhrasesAsync(listRequest, ct);

            return results.FirstOrDefault() ?? string.Empty;
        }

        public async Task<List<string>> TranslatePhrasesAsync(TranslatePhrasesListRequest request, CancellationToken ct)
        {
            if (request.Phrases == null || request.Phrases.Count == 0)
            {
                return new List<string>();
            }

            var route = $"/translate?api-version=3.0&from={request.FromLanguage}&to={request.ToLanguage}";

            var body = request.Phrases.Select(p => new { Text = p }).ToArray();
            var requestBody = JsonSerializer.Serialize(body);

            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, route);
            httpRequest.Content = new StringContent(requestBody, Encoding.UTF8, "application/json");

            httpRequest.Headers.Add("Ocp-Apim-Subscription-Key", _apiKey);
            httpRequest.Headers.Add("Ocp-Apim-Subscription-Region", _region);

            var response = await _httpClient.SendAsync(httpRequest, ct);    
            response.EnsureSuccessStatusCode();

            var jsonResponse = await response.Content.ReadAsStringAsync(ct);

            using var document = JsonDocument.Parse(jsonResponse);
            var results = new List<string>();

            var elements = document.RootElement.EnumerateArray().ToList();

            for (int i = 0; i < elements.Count; i++)
            {
                var originalPhrase = request.Phrases[i];

                var translatedText = elements[i]
                    .GetProperty("translations")[0]
                    .GetProperty("text")
                    .GetString() ?? string.Empty;

                if (!string.IsNullOrEmpty(originalPhrase) && !string.IsNullOrEmpty(translatedText))
                {
                    char originalFirstChar = originalPhrase[0];
                    char translatedFirstChar = translatedText[0];

                    if (char.IsUpper(originalFirstChar) && char.IsLower(translatedFirstChar))
                    {
                        translatedText = char.ToUpper(translatedFirstChar) + translatedText.Substring(1);
                    }
                    else if (char.IsLower(originalFirstChar) && char.IsUpper(translatedFirstChar))
                    {
                        translatedText = char.ToLower(translatedFirstChar) + translatedText.Substring(1);
                    }
                }

                results.Add(translatedText);
            }

            return results;
        }
    }
}