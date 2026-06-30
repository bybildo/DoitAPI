using Application.DTOs.Topics.Reqests;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    public class TopicController : ControllerBase
    {
        private readonly ITopicService _topicService;

        public TopicController(ITopicService topicService)
        {
            _topicService = topicService;
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody]AddTopicRequest request, CancellationToken ct)
        {
            await _topicService.CreateTopicAsync(request, ct);
            return Ok();
        }
    }
}
