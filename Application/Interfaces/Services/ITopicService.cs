using Application.DTOs.Topics.Reqests;
using Application.DTOs.Topics.Request;
using Application.DTOs.Topics.Responses;
using Domain.Entities;

namespace Application.Interfaces.Services
{
    public interface ITopicService
    {
        Task<Topic?> GetTopicByNameAsync(string name, CancellationToken ct);
        Task CreateTopicAsync(AddTopicRequest request, CancellationToken ct);
        Task<List<TopicResponse>?> GetTopicListByStringAsync(SearchTopicRequest request, CancellationToken ct);
        Task<List<string>> GetSupportedLanguageListAsync(CancellationToken ct);
    }
}
