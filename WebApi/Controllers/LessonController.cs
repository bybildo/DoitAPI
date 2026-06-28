using Application.DTOs.Lessons.Requests;
using Application.DTOs.Lessons.Responses;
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

        [HttpGet]
        public async Task<List<LessonsShortResponse>> GetShortList()
        {
            Guid userId = Guid.Parse("123e4567-e89b-12d3-a456-426614174000");
            return await _lessonService.GetLessonsShortListByUserIdAsync(userId);
        }
    }
}
