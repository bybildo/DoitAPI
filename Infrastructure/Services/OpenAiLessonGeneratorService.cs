using Application.DTOs.AI;
using Application.DTOs.Cards.Responses;
using Application.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using OpenAI;
using OpenAI.Chat;
using System.ClientModel;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Infrastructure.Services
{
    // Використовується безкоштовний GitHub ключ, вистачає на ~150 уроків на день
    public class OpenAiLessonGeneratorService : IAiLessonGeneratorService
    {
        private readonly ChatClient _chatClient;

        public OpenAiLessonGeneratorService(IConfiguration configuration)
        {
            var endpoint = configuration["AiSettings:Endpoint"] 
                           ?? throw new ArgumentNullException("AiSettings:Endpoint is missing");
            var apiKey = configuration["AiSettings:ApiKey"] 
                         ?? throw new ArgumentNullException("AiSettings:ApiKey is missing");
            var modelName = configuration["AiSettings:ModelName"] ?? "gpt-4o-mini";

            var options = new OpenAIClientOptions { Endpoint = new Uri(endpoint) };
            _chatClient = new ChatClient(modelName, new ApiKeyCredential(apiKey), options);
        }

        public async Task<List<CardResponse>> GenerateCardsAsync(AiLessonGeneratorRequest request, CancellationToken cancellationToken = default)
        {
            int cardsCount = request.CardsCount < 51 ? request.CardsCount : 50;

            var systemPrompt = $@"
              You are a flashcard generator. Create EXACTLY {cardsCount} cards based on the input.
              Return a JSON object with a 'cards' array containing 'term' and 'definition' strings.
              Rules:
              1. Adapt to input: create pairs, extract concepts from text, or expand on a broad topic.
              2. Strictly follow any specified languages for terms and definitions. Default to the input language.
              3. BE DIRECT: For language learning or vocabulary, output ONLY the direct translation or counterpart.
              4. Definitions must be accurate and never empty. Do not add explanatory text unless explicitly requested by the user.              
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
                Temperature = 0.2f,
                ResponseFormat = ChatResponseFormat.CreateJsonObjectFormat() 
            };

            ClientResult<ChatCompletion> response;

            try
            {
                response = await _chatClient.CompleteChatAsync(messages, chatOptions, cancellationToken);
            }
            catch (ClientResultException ex) when (ex.Status == 429)
            {
                // Додати логер
                return new List<CardResponse>();
            }
            catch (ClientResultException ex)
            {
                return new List<CardResponse>();
            }

            var jsonContent = response.Value.Content[0].Text;

            if (string.IsNullOrWhiteSpace(jsonContent))
            {
                return new List<CardResponse>();
            }

            try
            {
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var wrapper = JsonSerializer.Deserialize<AiResponseWrapper>(jsonContent, options);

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