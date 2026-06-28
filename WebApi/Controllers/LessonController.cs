using Application.DTOs.Lessons.Requests;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    public class LessonController : ControllerBase
    {
        ILessonService _lessonService;
        public LessonController(ILessonService lessonService)
        {
            _lessonService = lessonService;
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody]AddLessonRequest lesson)
        {
            Guid lessonId = await _lessonService.AddAsync(lesson);
            return Ok(lessonId);
        }
    }
}
