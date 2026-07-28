using Application.DTOs.Cards.Responses;
using Application.DTOs.External;
using Application.Interfaces.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/generateLesson")]
    public class AiLessonGeneratorController : BaseController
    {
        private readonly IAiLessonGeneratorService aiLessonGeneratorService;

        public AiLessonGeneratorController(IAiLessonGeneratorService aiLessonGeneratorService)
        {
            this.aiLessonGeneratorService = aiLessonGeneratorService;
        }

        [HttpPost]
        public async Task<List<CardResponse>> Generate([FromBody] AiLessonGeneratorRequest request, CancellationToken ct)
        {
            return await aiLessonGeneratorService.GenerateCardsAsync(request, ct);
        }
    }
}
