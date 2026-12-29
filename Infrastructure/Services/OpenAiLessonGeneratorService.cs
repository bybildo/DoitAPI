using Application.DTOs.AI;
using Application.DTOs.Cards.Responses;
using Application.DTOs.Widgets.Requests;
using Application.Interfaces.External;
using Azure.AI.OpenAI;
using Domain.Entities.Witdgets;
using Domain.Enums;
using Microsoft.Extensions.Configuration;
using OpenAI.Chat;
using System.ClientModel;
using System.ClientModel.Primitives;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Infrastructure.Services
{
    public class OpenAiLessonGeneratorService : IAiLessonGeneratorService, IAiDailyWordGenerator
    {
        private readonly ChatClient _chatClient;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public OpenAiLessonGeneratorService(IConfiguration configuration)
        {
            var endpointStr = configuration["AiSettings:AzureOpenAIendpoint"]
                            ?? throw new ArgumentNullException("AiSettings:Azure OpenAI endpoint is missing");

            var baseEndpoint = endpointStr.Replace("/openai/v1", "");

            var apiKey = configuration["AiSettings:ApiKey"]
                         ?? throw new ArgumentNullException("AiSettings:ApiKey is missing");

            var deploymentName = configuration["AiSettings:ModelName"] ?? "gpt-5-mini";

            var clientOptions = new AzureOpenAIClientOptions
            {
                RetryPolicy = new ClientRetryPolicy(maxRetries: 4)
            };

            var azureClient = new AzureOpenAIClient(new Uri(baseEndpoint), new ApiKeyCredential(apiKey), clientOptions);

            _chatClient = azureClient.GetChatClient(deploymentName);
        }

        #region LessonCards
        public async Task<List<CardResponse>> GenerateCardsAsync(AiLessonGeneratorRequest request, CancellationToken cancellationToken = default)
        {
            int cardsCount = request.CardsCount < 51 ? request.CardsCount : 50;

            var systemPrompt = $@"
 You are a flashcard generator. Create EXACTLY {cardsCount} cards based on the input.
 Return a JSON object with a 'cards' array containing objects with these exact properties:
 - 'term' (string, required)
 - 'definition' (string, required)
 - 'termImageUrl' (string or null)
 - 'definitionImageUrl' (string or null)

 Rules:
 1. Adapt to input: create pairs, extract concepts from text, or expand on a broad topic.
 2. If 'From Language' and 'To Language' are provided in the user prompt, you MUST output 'term' strictly in the 'From Language' and 'definition' strictly in the 'To Language'. Do NOT mix them up. Default to the input language.
 3. BE DIRECT: For language learning or vocabulary, output ONLY the direct translation or counterpart.
 4. Definitions must be accurate and never empty unless the user specifies otherwise. Do not add explanatory text unless explicitly requested.
 5. **IMAGE RULE: Set 'termImageUrl' and 'definitionImageUrl' to null by default. Add image URLs ONLY IF the user explicitly requests images or visual aids in their prompt.**      
 ";

            var userPrompt = $"Topic: {request.Topic}\nUser Input: {request.UserPrompt}\nTarget Count: {cardsCount}";
            if (request.Topic == "Language") userPrompt += $"\nFrom Language: {request.FromLanguage}\nTo Language: {request.ToLanguage}";

            var userMessageParts = new List<ChatMessageContentPart>
            {
                ChatMessageContentPart.CreateTextPart(userPrompt)
            };

            if (!string.IsNullOrWhiteSpace(request.PictureUrl) && request.PictureUrl.StartsWith("data:image"))
            {
                var parts = request.PictureUrl.Split(',');

                if (parts.Length == 2)
                {
                    var metaPart = parts[0];
                    var base64Data = parts[1];

                    var mimeType = metaPart.Replace("data:", "").Replace(";base64", "");
                    byte[] imageBytes = Convert.FromBase64String(base64Data);

                    userMessageParts.Add(ChatMessageContentPart.CreateImagePart(
                        BinaryData.FromBytes(imageBytes),
                        mimeType
                    ));
                }
            }

            var messages = new List<ChatMessage>
            {
                new SystemChatMessage(systemPrompt),
                new UserChatMessage(userMessageParts)
            };

            var chatOptions = new ChatCompletionOptions
            {
                ResponseFormat = ChatResponseFormat.CreateJsonObjectFormat()
            };

            ClientResult<ChatCompletion> response;

            try
            {
                response = await _chatClient.CompleteChatAsync(messages, chatOptions, cancellationToken);

                var usage = response.Value.Usage;

                Console.WriteLine(
                    $"AI usage: input={usage.InputTokenCount}, " +
                    $"output={usage.OutputTokenCount}, " +
                    $"total={usage.TotalTokenCount}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                Console.WriteLine(ex.Message);
                return new List<CardResponse>();
            }

            var jsonContent = response.Value.Content[0].Text;

            if (string.IsNullOrWhiteSpace(jsonContent))
            {
                return new List<CardResponse>();
            }

            try
            {
                var wrapper = JsonSerializer.Deserialize<AiResponseWrapper>(jsonContent, JsonOptions);

                var aiCards = wrapper?.Cards ?? new List<AiGeneratedCardResponse>();

                return MapToCardResponses(aiCards);
            }
            catch (JsonException)
            {
                return new List<CardResponse>();
            }
        }

        private class AiResponseWrapper
        {
            [JsonPropertyName("cards")]
            public List<AiGeneratedCardResponse> Cards { get; set; } = new();
        }

        private record AiGeneratedCardResponse
        {
            [JsonPropertyName("term")]
            public string Term { get; init; } = string.Empty;

            [JsonPropertyName("definition")]
            public string Definition { get; init; } = string.Empty;

            [JsonPropertyName("termImageUrl")]
            public string? TermImageUrl { get; init; } = null;

            [JsonPropertyName("definitionImageUrl")]
            public string? DefinitionImageUrl { get; init; } = null;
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
                Definition = card.Definition ?? string.Empty,
                TermImageUrl = card.TermImageUrl,
                DefinitionImageUrl = card.DefinitionImageUrl
            }).ToList();
        }
        #endregion

        #region DailyWords
        public async Task<List<CreateDailyWordRequest>> GenerateDailyWordsAsync(int count, IEnumerable<string> supportedLanguages, IEnumerable<string> excludeWords, CancellationToken ct)
        {
            var languagesList = supportedLanguages
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var excludedList = excludeWords
                .Where(w => !string.IsNullOrWhiteSpace(w))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var allowedPos = string.Join(", ", Enum.GetNames<PartOfSpeechType>());
            var languagesStr = string.Join(", ", languagesList);

            var systemPrompt = $@"
You are an expert English vocabulary curator for a language learning app.
Generate EXACTLY {count} distinct, practical, and interesting English words or expressions (B1–C1 level) for 'Word of the Day'.

Return a JSON object with a 'words' array containing objects with these exact properties:
- 'targetWord' (string, required): the English word or phrase in base/dictionary form.
- 'partOfSpeech' (string, required): MUST be strictly one of: [{allowedPos}].
- 'transcription' (string or null): standard US IPA transcription enclosed in slashes, e.g. '/ˌser.ənˈdɪp.ə.ti/'.
- 'example' (string, required): one natural, vivid English sentence (6–12 words) using the targetWord in context.
- 'translations' (object, required): dictionary where keys are language codes [{languagesStr}], and each value is an object with:
  - 'translation' (string, required): 1–2 natural equivalents in that language (for 'en', provide a short, clear simple-English definition or synonym).
  - 'exampleTranslation' (string, required): natural, idiomatic translation of 'example' into that language (for 'en', set to empty string """").

Rules:
1. NEVER use any word from the Forbidden Words list.
2. Vary parts of speech and topics across the {count} items (avoid repeating overused AI clichés like 'serendipity', 'ephemeral', 'resilience' unless truly needed).
3. Translate naturally as a native speaker would say it, avoiding literal word-for-word calques.
4. Ensure 'translations' contains an entry for EVERY requested language code: [{languagesStr}].";

            var excludedText = excludedList.Count > 0 ? string.Join(", ", excludedList) : "none";

            var userPrompt = $"Target Count: {count}\nSupported Languages: {languagesStr}\nForbidden Words (DO NOT USE): {excludedText}";

            var messages = new List<ChatMessage>
            {
                new SystemChatMessage(systemPrompt),
                new UserChatMessage(userPrompt)
            };

            var chatOptions = new ChatCompletionOptions
            {
                ResponseFormat = ChatResponseFormat.CreateJsonObjectFormat()
            };

            ClientResult<ChatCompletion> response;

            try
            {
                response = await _chatClient.CompleteChatAsync(messages, chatOptions, ct);

                var usage = response.Value.Usage;
                Console.WriteLine(
                    $"DailyWords AI usage: input={usage.InputTokenCount}, " +
                    $"output={usage.OutputTokenCount}, " +
                    $"total={usage.TotalTokenCount}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return new List<CreateDailyWordRequest>();
            }

            var jsonContent = response.Value.Content[0].Text;

            if (string.IsNullOrWhiteSpace(jsonContent))
            {
                return new List<CreateDailyWordRequest>();
            }

            try
            {
                var wrapper = JsonSerializer.Deserialize<AiDailyWordsWrapper>(jsonContent, JsonOptions);
                var aiWords = wrapper?.Words ?? new List<AiGeneratedDailyWord>();

                return MapToDailyWordRequests(aiWords, excludedList);
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"DailyWords JSON parse error: {ex.Message}");
                return new List<CreateDailyWordRequest>();
            }
        }

        private class AiDailyWordsWrapper
        {
            [JsonPropertyName("words")]
            public List<AiGeneratedDailyWord> Words { get; set; } = new();
        }

        private record AiGeneratedDailyWord
        {
            [JsonPropertyName("targetWord")]
            public string TargetWord { get; init; } = string.Empty;

            [JsonPropertyName("partOfSpeech")]
            public string PartOfSpeech { get; init; } = string.Empty;

            [JsonPropertyName("transcription")]
            public string? Transcription { get; init; }

            [JsonPropertyName("example")]
            public string Example { get; init; } = string.Empty;

            [JsonPropertyName("translations")]
            public Dictionary<string, DailyWordTranslation> Translations { get; init; } = new();
        }

        private static List<CreateDailyWordRequest> MapToDailyWordRequests(
            List<AiGeneratedDailyWord> aiWords,
            List<string> excludedList)
        {
            if (aiWords == null || aiWords.Count == 0)
            {
                return new List<CreateDailyWordRequest>();
            }

            var excludedSet = new HashSet<string>(excludedList, StringComparer.OrdinalIgnoreCase);
            var seenInBatch = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var result = new List<CreateDailyWordRequest>();

            foreach (var item in aiWords)
            {
                if (string.IsNullOrWhiteSpace(item.TargetWord) || string.IsNullOrWhiteSpace(item.Example))
                    continue;

                var normalizedWord = item.TargetWord.Trim();

                if (excludedSet.Contains(normalizedWord) || !seenInBatch.Add(normalizedWord))
                    continue;

                if (!Enum.TryParse<PartOfSpeechType>(item.PartOfSpeech?.Trim(), ignoreCase: true, out var parsedPos))
                {
                    parsedPos = Domain.Enums.PartOfSpeechType.Noun;
                }

                result.Add(new CreateDailyWordRequest
                {
                    Date = null,
                    TargetWord = normalizedWord,
                    PartOfSpeech = parsedPos,
                    Transcription = string.IsNullOrWhiteSpace(item.Transcription) ? null : item.Transcription.Trim(),
                    Example = item.Example.Trim(),
                    Translations = item.Translations ?? new Dictionary<string, DailyWordTranslation>()
                });
            }

            return result;
        }
        #endregion
    }
}