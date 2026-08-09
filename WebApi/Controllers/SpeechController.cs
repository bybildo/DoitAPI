using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/speech")]
    public class SpeechController : BaseController
    {
        private readonly ILessonService _lessonService;

        public SpeechController(ILessonService lessonService)
        {
            _lessonService = lessonService;
        }

        [HttpPost]
        public async Task<IActionResult> GetSpeech(CancellationToken ct)
        {
            return Ok();
        }
    }
}
