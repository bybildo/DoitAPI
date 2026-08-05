using Application.DTOs.Cards.Responses;
using Application.DTOs.External.QuizletExport;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/quizletExport")]
    public class QuizletController : BaseController
    {
        private readonly IQuizletService _quizletService;

        public QuizletController(IQuizletService quizletService)
        {
            _quizletService = quizletService;
        }

        [HttpPost]
        public async Task<List<CardResponse>?> GetCards([FromBody] QuizletExportRequest request, CancellationToken ct)
        {
            var cards = await _quizletService.ExportCardFromQuizlet(request, ct);
            if (cards == null) return null;

            return cards;
        }
    }
}
