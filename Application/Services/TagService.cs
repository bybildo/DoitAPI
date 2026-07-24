using Application.DTOs.Tag.Request;
using Application.DTOs.Tag.Responses;
using Application.Interfaces.Services;
using Infrastructure.Persistence.Repositories;

namespace Application.Services
{
    public class TagService : ITagService
    {
        private readonly ITagRepository _tagRepository;

        public TagService(ITagRepository tagRepository)
        {
            _tagRepository = tagRepository;
        }

        public async Task<List<TagResponse>?> GetTagListByStringAsync(SearchTagsRequest request, CancellationToken ct)
        {
            var searchTags = await _tagRepository.GetListByTextAsync(request.Text, ct, request.Limit);
            return searchTags.Select(x => new TagResponse(){ Text = x.Text }).ToList();
        }
    }
}
