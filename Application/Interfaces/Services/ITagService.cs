using Application.DTOs.Search.Requests;
using Application.DTOs.Tag.Request;
using Application.DTOs.Tag.Responses;

namespace Application.Interfaces.Services
{
    public interface ITagService
    {
        Task<List<TagResponse>?> GetTagListByStringAsync(SearchTagsRequest request, CancellationToken ct);
        Task<List<TagSearchResponse>> GetTagListByTextForSearchAsync(long userId, SearchRequest request, CancellationToken ct);
    }
}