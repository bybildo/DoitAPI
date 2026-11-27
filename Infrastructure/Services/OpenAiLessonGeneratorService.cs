using Application.DTOs.AI;
using Application.DTOs.Cards.Responses;
using Application.Interfaces.Services;
using Azure.AI.OpenAI;
using Microsoft.Extensions.Configuration;
using OpenAI.Chat;
using System.ClientModel;
using System.ClientModel.Primitives;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Infrastructure.Services
{
    public class OpenAiLessonGeneratorService : IAiLessonGeneratorService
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
    }
}