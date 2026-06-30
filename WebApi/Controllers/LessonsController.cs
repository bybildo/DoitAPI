using Application.DTOs.Lessons.Requests;
using Application.DTOs.Lessons.Responses;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    public class LessonsController : ControllerBase
    {
        ILessonService _lessonService;
        public LessonsController(ILessonService lessonService)
        {
            _lessonService = lessonService;
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody]AddLessonRequest lesson, CancellationToken ct)
        {
            Guid lessonId = await _lessonService.AddAsync(lesson, ct);
            return Ok(lessonId);
        }

        [HttpGet("myLessonsShortList")]
        public async Task<List<LessonsShortListResponse>> GetShortList([FromQuery] int? limit, CancellationToken ct)
        {
            Guid userId = Guid.Parse("123e4567-e89b-12d3-a456-426614174000");
            return await _lessonService.GetLessonsShortListByUserIdAsync(userId, limit, ct);
        }
    }
}
