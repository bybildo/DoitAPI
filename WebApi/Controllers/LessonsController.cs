using Application.DTOs.Cards.Responses;
using Application.DTOs.Lessons.Requests;
using Application.DTOs.Lessons.Responses;
using Application.Interfaces.Services;
using Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{

    [Route("api/lessons")]
    public class LessonsController : BaseController
    {
        ILessonService _lessonService;
        public LessonsController(ILessonService lessonService)
        {
            _lessonService = lessonService;
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Add([FromBody]AddLessonRequest lesson, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();

            Guid lessonId = await _lessonService.AddAsync(userId, lesson, ct);
            return Ok(lessonId);
        }

        [HttpGet("myLessonsShortList")]
        [Authorize]
        public async Task<List<LessonsShortListResponse>> GetShortList([FromQuery] int? limit, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            return await _lessonService.GetLessonsShortListByUserIdAsync(userId, limit, ct);
        }

        [HttpGet("{lessonId:guid}")]
        [AllowAnonymous]
        public async Task<LessonResponse> Get([FromRoute] Guid lessonId, CancellationToken ct)
        {
            var userId = await GetUserIdAsync(true);
            return await _lessonService.GetLessonByIdAsync(userId, lessonId, ct);
        }


        [HttpGet("{lessonId:guid}/cards")]
        [AllowAnonymous]
        public async Task<List<CardResponse>> GetCards([FromRoute] Guid lessonId, CancellationToken ct)
        {
            var userId = await GetUserIdAsync(true);
            return await _lessonService.GetCardsByLessonIdAsync(userId, lessonId, ct);
        }

        [HttpPost("settings/updateMemorization")]
        [Authorize]
        public async Task<IActionResult> AddMemorization([FromBody] UpdateLearningMemorizationRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            await _lessonService.AddLessonMemorizationAsync(userId, request, ct);
            return Ok();
        }

        [HttpPost("drafts")]
        [Authorize]
        public async Task<IActionResult> AddLessonDraft([FromBody] AddLessonDraftRequest request, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            await _lessonService.AddOrUpdateDraftAsync(userId, request, ct);
            return Ok();
        }

        [HttpGet("drafts/{draftId:guid}")]
        [Authorize]
        public async Task<LessonDraftResponse> AddLessonDraft([FromRoute] Guid draftId, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            return await _lessonService.GetDraftAsync(userId, draftId, ct);
        }

        [HttpDelete("drafts/{draftId:guid}")]
        [Authorize]
        public async Task<IActionResult> DeleteLessonDraft([FromRoute] Guid draftId, CancellationToken ct)
        {
            var userId = await GetUserIdAsync();
            await _lessonService.DeleteDraftAsync(userId, draftId, ct);
            return Ok();
        }
    }
}
