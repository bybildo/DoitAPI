using Application.DTOs.External.Translator;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/translate")]
    public class TranslatorController : BaseController
    {
        private readonly ITranslatorService _translatorService;
        public TranslatorController(ITranslatorService translatorService)
        {
            _translatorService = translatorService;
        }

        [HttpPost("phrase")]
        public async Task<IActionResult> TranslatePhrase([FromBody] TranslatePhraseRequest request, CancellationToken ct)
        {
            var translatedPhrase = await _translatorService.TranslatePhraseAsync(request, ct);
            return Ok(translatedPhrase);
        }

        [HttpPost("phrases")]
        public async Task<IActionResult> TranslatePhrases([FromBody] TranslatePhrasesListRequest request, CancellationToken ct)
        {
            var translatedPhrases = await _translatorService.TranslatePhrasesAsync(request, ct);
            return Ok(translatedPhrases);
        }
    }
}
