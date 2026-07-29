using Application.DTOs.Cards.Responses;
using Application.DTOs.Lessons.Requests;
using Application.DTOs.Lessons.Responses;
using Application.Interfaces.Services;
using Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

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
            var userId = await GetUserId();

            Guid lessonId = await _lessonService.AddAsync(userId, lesson, ct);
            return Ok(lessonId);
        }

        [HttpGet("myLessonsShortList")]
        [Authorize]
        public async Task<List<LessonsShortListResponse>> GetShortList([FromQuery] int? limit, CancellationToken ct)
        {
            var userId = await GetUserId();
            return await _lessonService.GetLessonsShortListByUserIdAsync(userId, limit, ct);
        }

        [HttpGet("{lessonId:guid}")]
        [AllowAnonymous]
        public async Task<LessonResponse> Get([FromRoute] Guid lessonId, CancellationToken ct)
        {
            var userId = await GetUserId(true);
            return await _lessonService.GetLessonByIdAsync(userId, lessonId, ct);
        }


        [HttpGet("{lessonId:guid}/cards")]
        [AllowAnonymous]
        public async Task<List<CardResponse>> GetCards([FromRoute] Guid lessonId, CancellationToken ct)
        {
            var userId = await GetUserId(true);
            return await _lessonService.GetCardsByLessonIdAsync(userId, lessonId, ct);
        }

        [HttpPost("settings/updateMemorization")]
        [Authorize]
        public async Task<IActionResult> AddMemorization([FromBody] UpdateLearningMemorizationRequest request, CancellationToken ct)
        {
            var userId = await GetUserId();
            await _lessonService.AddLessonMemorizationAsync(userId, request, ct);
            return Ok();
        }   
    }
}
