using Application.DTOs.AI;
using Application.DTOs.Cards.Responses;
using Application.Interfaces.Services;
using Domain.Constants;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace WebApi.Controllers
{
    [Route("api/generateLesson")]
    public class AiLessonGeneratorController : BaseController
    {
        private readonly IAiLessonGeneratorService aiLessonGeneratorService;
        private readonly IDocumentExtractorService documentExtractorService;

        public AiLessonGeneratorController(IAiLessonGeneratorService aiLessonGeneratorService, IDocumentExtractorService documentExtractorService)
        {
            this.aiLessonGeneratorService = aiLessonGeneratorService;
            this.documentExtractorService = documentExtractorService;
        }

        [HttpPost]
        public async Task<List<CardResponse>> Generate([FromBody] AiLessonGeneratorRequest request, CancellationToken ct)
        {
            return await aiLessonGeneratorService.GenerateCardsAsync(request, ct);
        }

        public record AiLessonGeneratorWithFileRequest
        {
            [MaxLength(100)]
            public string Topic { get; init; } = "";
            [MaxLength(LessonConstants.MaxGenerateLessonsLength)]
            public string? UserPrompt { get; init; } = "";
            public int CardsCount { get; init; } = 5;
            [MaxLength(2)]
            public string? FromLanguage { get; init; } = "en";
            [MaxLength(2)]
            public string? ToLanguage { get; init; } = "en";
            [Required]
            public IFormFile File { get; set; }
        }

        [HttpPost("file")]
        public async Task<IActionResult> GenerateCardsFromFile([FromForm] AiLessonGeneratorWithFileRequest request, CancellationToken ct)
        {
            if (request.File == null || request.File.Length == 0)
                return BadRequest("No file is selected or it is empty.");

            const long maxFileSizeBytes = 10 * 1024 * 1024;
            if (request.File.Length > maxFileSizeBytes)
                return BadRequest("The file size exceeds the allowable limit of 10 MB.");

            try
            {
                var extension = Path.GetExtension(request.File.FileName).ToLowerInvariant();

                var response = await documentExtractorService.ProcessUploadedFileAsync(request.File.OpenReadStream(), extension, ct);

                if (string.IsNullOrWhiteSpace(response.Text))
                {
                    return BadRequest("The text in the uploaded file could not be found.");
                }

                var pictureUrl = response.extractor is ImageBase64Extractor ? response.Text : null;
                var userPrompt = response.extractor is ImageBase64Extractor ? request.UserPrompt : request.UserPrompt + " " + response.Text;

                var requestWithText = new AiLessonGeneratorRequest
                {
                    Topic = request.Topic,
                    UserPrompt = userPrompt,
                    CardsCount = request.CardsCount,
                    PictureUrl = pictureUrl,
                    FromLanguage = request.FromLanguage,
                    ToLanguage = request.ToLanguage
                };

                var cards = await aiLessonGeneratorService.GenerateCardsAsync(requestWithText, ct);

                return Ok(cards);
            }
            catch (NotSupportedException ex)
            {
                // Фабрика кине цю помилку, якщо користувач завантажить, наприклад, .excel
                return BadRequest(new { error = ex.Message });
            }
            catch (OperationCanceledException)
            {
                // Користувач закрив вкладку браузера до завершення генерації
                return StatusCode(499, "Запит скасовано клієнтом.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return StatusCode(500, "Internal server error while processing the document.");
            }
        }

    }
}
