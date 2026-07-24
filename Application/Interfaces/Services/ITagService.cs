using Application.DTOs.Tag.Request;
using Application.DTOs.Tag.Responses;

namespace Application.Interfaces.Services
{
    public interface ITagService
    {
        Task<List<TagResponse>?> GetTagListByStringAsync(SearchTagsRequest request, CancellationToken ct);
    }
}