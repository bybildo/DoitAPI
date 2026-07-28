using Application.DTOs.AI;
using Application.DTOs.Cards.Responses;
using Application.Interfaces.Services;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;


namespace Infrastructure.Services
{
    public class OllamaLessonGeneratorService : IAiLessonGeneratorService
    {
        private readonly HttpClient _httpClient;
        private const string ModelName = "gemma2:9b";

        public OllamaLessonGeneratorService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("http://localhost:11434");
            _httpClient.Timeout = TimeSpan.FromMinutes(5);
        }

        public async Task<List<CardResponse>> GenerateCardsAsync(AiLessonGeneratorRequest request, CancellationToken cancellationToken = default)
        {
            var systemPrompt = $@"
                You are an educational flashcard generator for a spaced repetition app.
                Your GOAL is to generate EXACTLY {request.CardsCount} flashcards.
                
                CRITICAL RULES FOR PROCESSING USER INPUT:
                1. RELATIONAL PATTERNS: If the input implies a pair (e.g., 'Country - Capital', 'Word (En) - Translation (Uk)'), generate {request.CardsCount} real-world PAIRS.
                   - Put the first item in ""term"" and its counterpart in ""definition"".
                   - STRICT LANGUAGE COMPLIANCE: If the user specifies languages for the pair (e.g., 'країна (українською) - столиця (англійською)'), you MUST strictly follow this for EACH field separately (e.g., term: ""Франція"", definition: ""Paris"").
                2. GENERAL TOPICS: If the input is a broad topic (e.g., 'A1 level', 'Biology'), generate specific concepts or vocabulary words for the ""term"" and write their actual, detailed meanings in the ""definition"".
                3. EXTRACTION: If the input is a large text, extract {request.CardsCount} key terms and their context-based definitions.
                4. NO EMPTY FIELDS: The ""definition"" field MUST NEVER be empty. Every term MUST have a valid counterpart or explanation.
                
                OUTPUT FORMAT:
                Respond ONLY with a JSON object matching this exact schema:
                {{
                  ""plan"": ""Briefly explain your strategy AND explicitly state which language you will use for the 'term' and 'definition' based on user input."",
                  ""cards"": [
                    {{ ""term"": ""..."", ""definition"": ""..."" }}
                  ]
                }}
                DEFAULT LANGUAGE: If no specific languages are requested, use the language of the User Input. No markdown formatting.
                ";

            var userPrompt = $"Topic: {request.Topic}\nUser Input: {request.UserPrompt}\nTarget Count: {request.CardsCount}";
            if (request.Topic == "Language") userPrompt += $"\nFrom Language: {request.FromLanguage}\nTo Language: {request.ToLanguage}";

            var requestBody = new
            {
                model = ModelName,
                format = "json",
                stream = false,
                messages = new[]
                {
                    new { role = "system", content = systemPrompt },
                    new { role = "user", content = userPrompt }
                },
                options = new
                {
                    temperature = 0.2,
                    num_predict = 2048
                }
            };

            var response = await _httpClient.PostAsJsonAsync("/api/chat", requestBody, cancellationToken);
            response.EnsureSuccessStatusCode();

            var responseData = await response.Content.ReadFromJsonAsync<OllamaChatResponse>(cancellationToken: cancellationToken);

            var jsonContent = responseData?.Message?.Content;

            if (string.IsNullOrWhiteSpace(jsonContent))
            {
                return new List<CardResponse>();
            }

            //Console.OutputEncoding = System.Text.Encoding.UTF8;
            //Console.WriteLine($"Raw AI Response:\n{jsonContent}");

            try
            {
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

                var wrapper = JsonSerializer.Deserialize<AiResponseWrapper>(jsonContent, options);

                var aiCards = wrapper?.Cards ?? new List<AiGeneratedCardResponse>();

                return MapToCardResponses(aiCards);
            }
            catch (JsonException ex)
            {
                //Console.WriteLine($"JSON Parse Error: {ex.Message}");
                return new List<CardResponse>();
            }
        }

        private class AiResponseWrapper
        {
            [JsonPropertyName("plan")]
            public string Plan { get; set; } = string.Empty;

            [JsonPropertyName("cards")]
            public List<AiGeneratedCardResponse> Cards { get; set; } = new();
        }

        private class OllamaChatResponse
        {
            [JsonPropertyName("message")]
            public OllamaMessage Message { get; set; } = new();
        }

        private class OllamaMessage
        {
            [JsonPropertyName("content")]
            public string Content { get; set; } = string.Empty;
        }

        private record AiGeneratedCardResponse
        {
            public string Term { get; init; }
            public string Definition { get; init; }
        }

        private List<CardResponse> MapToCardResponses(List<AiGeneratedCardResponse> aiCards)
        {
            if (aiCards == null || aiCards.Count == 0)
            {
                return new List<CardResponse>();
            }

            return aiCards.Select((card, index) => new CardResponse
            {
                Id = index,
                Term = card.Term ?? string.Empty,
                Definition = card.Definition ?? string.Empty
            }).ToList();
        }
    }
}
