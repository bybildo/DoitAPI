using Application.DTOs.Topics.Reqests;
using Application.DTOs.Topics.Request;
using Application.DTOs.Topics.Responses;

namespace Application.Interfaces.Services
{
    public interface ITopicService
    {
        Task<int?> GetTopicIdAsync(string name, CancellationToken ct);
        Task CreateTopicAsync(AddTopicRequest request, CancellationToken ct);
        Task<List<TopicResponse>?> GetTopicListByStringAsync(SearchTopicRequest request, CancellationToken ct);
        Task<List<string>> GetSupportedLanguageListAsync(CancellationToken ct);
    }
}
