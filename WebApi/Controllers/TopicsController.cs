using Application.DTOs.Topics.Reqests;
using Application.DTOs.Topics.Request;
using Application.DTOs.Topics.Responses;
using Application.Interfaces.Services;
using Azure.Core;
using Domain.Constants;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/topics")]
    public class TopicsController : BaseController
    {
        private readonly ITopicService _topicService;

        public TopicsController(ITopicService topicService)
        {
            _topicService = topicService;
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] AddTopicRequest[] requests, CancellationToken ct)
        {
            var exceptions = new List<string>();

            foreach (var item in requests)
            {
                try
                {
                    await _topicService.CreateTopicAsync(item, ct);
                }
                catch (Exception ex)
                {
                    exceptions.Add(ex.Message);
                }
            }

            if (exceptions.Count > 0)
                return BadRequest(exceptions);

            return Ok();
        }

        [HttpGet("search")]
        public async Task<List<TopicResponse>?> Search([FromQuery] SearchTopicRequest searchTopicsRequest, CancellationToken ct)
        {
            return await _topicService.GetTopicListByStringAsync(searchTopicsRequest, ct);
        }

        [HttpGet("languagesList")]
        public async Task<List<string>> GetMyTopics(CancellationToken ct)
        {
            return await _topicService.GetSupportedLanguageListAsync(ct);
        }
    }
}
