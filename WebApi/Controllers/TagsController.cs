using Application.DTOs.Tag.Request;
using Application.DTOs.Tag.Responses;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/tags")]
    public class TagsController : BaseController
    {
        private readonly ITagService _tagService;

        public TagsController(ITagService tagService)
        {
            _tagService = tagService;
        }

        [HttpGet("search")]
        public async Task<List<TagResponse>?> Search([FromQuery]SearchTagsRequest tagsRequest, CancellationToken ct)
        {
            return await _tagService.GetTagListByStringAsync(tagsRequest, ct);
        }
    }
}
