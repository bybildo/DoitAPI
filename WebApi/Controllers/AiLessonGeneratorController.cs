using Application.DTOs.Cards.Responses;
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

        [HttpGet]
        public async Task<List<CardResponse>> Generate([FromQuery]string topic, string text, int count, CancellationToken ct)
        {
            return await aiLessonGeneratorService.GenerateCardsAsync(topic, text, count, ct);
        }
    }
}
